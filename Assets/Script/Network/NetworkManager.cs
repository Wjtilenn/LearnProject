using System;
using System.Collections.Generic;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using MemoryPack;
using NetworkProtocol;
using UnityEngine;

public class NetworkManager : MonoBehaviour {
    private static NetworkManager _instance;
    public static NetworkManager Instance => _instance;

    [Header("网络配置")]
    [SerializeField] private string _host = "127.0.0.1";
    [SerializeField] private int _port = 8888;

    private TcpClient _tcpClient;
    private NetworkStream _stream;
    private CancellationTokenSource _cts;

    /// <summary>
    /// 接收缓冲区（累积粘包数据）
    /// </summary>
    private readonly List<byte> _receiveBuffer = new List<byte>();

    /// <summary>
    /// 用于接收数据的临时缓冲区
    /// </summary>
    private readonly byte[] _tempBuffer = new byte[1024 * 64];

    /// <summary>
    /// 是否已连接
    /// </summary>
    public bool IsConnected => _tcpClient?.Connected ?? false;

    /// <summary>
    /// 消息回调字典：Opcode -> Action<byte[]>
    /// </summary>
    private readonly Dictionary<ushort, Action<byte[]>> _messageHandlers =
        new Dictionary<ushort, Action<byte[]>>();

    private void Awake() {
        if (_instance != null) {
            Destroy(gameObject);
            return;
        }

        _instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void OnDestroy() {
        Disconnect();
    }

    public async Task ConnectAsync(string host = null, int port = 0) {
        if (!string.IsNullOrEmpty(host))
            _host = host;
        if (port > 0)
            _port = port;

        try {
            Disconnect();

            _cts = new CancellationTokenSource();
            _tcpClient = new TcpClient();

            Debug.Log($"[NetworkManager] 正在连接服务器 {_host}:{_port}...");
            await _tcpClient.ConnectAsync(_host, _port);

            _stream = _tcpClient.GetStream();

            Debug.Log($"[NetworkManager] 连接服务器成功!");

            // 启动接收循环
            _ = ReceiveLoopAsync(_cts.Token);
        } catch (Exception ex) {
            Debug.LogError($"[NetworkManager] 连接失败: {ex.Message}");
            Disconnect();
        }
    }

    public void Disconnect() {
        _cts?.Cancel();
        _cts?.Dispose();
        _cts = null;

        _stream?.Close();
        _stream?.Dispose();
        _stream = null;

        _tcpClient?.Close();
        _tcpClient?.Dispose();
        _tcpClient = null;

        _receiveBuffer.Clear();

        Debug.Log("[NetworkManager] 已断开连接");
    }

    /// <summary>
    /// 注册消息处理器
    /// </summary>
    public void RegisterHandler(ushort opcode, Action<byte[]> handler) {
        _messageHandlers[opcode] = handler;
    }

    /// <summary>
    /// 取消注册消息处理器
    /// </summary>
    public void UnregisterHandler(ushort opcode) {
        _messageHandlers.Remove(opcode);
    }

    /// <summary>
    /// 发送消息（泛型版本）
    /// </summary>
    public void Send<T>(ushort opcode, T message, uint rpcId = 0) where T : INetMessage {
        if (!IsConnected) {
            Debug.LogWarning("[NetworkManager] 未连接，无法发送消息");
            return;
        }

        try {
            byte[] packet = PacketWriter.Write(opcode, rpcId, message);
            _stream.Write(packet, 0, packet.Length);
        } catch (Exception ex) {
            Debug.LogError($"[NetworkManager] 发送消息失败: {ex.Message}");
            Disconnect();
        }
    }

    /// <summary>
    /// 发送消息（byte[] 版本）
    /// </summary>
    public void SendRaw(ushort opcode, byte[] body, uint rpcId = 0) {
        if (!IsConnected) {
            Debug.LogWarning("[NetworkManager] 未连接，无法发送消息");
            return;
        }

        try {
            byte[] packet = PacketWriter.WritePacket(opcode, rpcId, body);
            _stream.Write(packet, 0, packet.Length);
        } catch (Exception ex) {
            Debug.LogError($"[NetworkManager] 发送消息失败: {ex.Message}");
            Disconnect();
        }
    }

    /// <summary>
    /// 接收循环（异步）
    /// </summary>
    private async Task ReceiveLoopAsync(CancellationToken token) {
        try {
            while (!token.IsCancellationRequested && _tcpClient.Connected) {
                int bytesRead = await _stream.ReadAsync(_tempBuffer, 0, _tempBuffer.Length, token);

                if (bytesRead <= 0) {
                    Debug.Log("[NetworkManager] 服务器关闭连接");
                    break;
                }

                // 将收到的数据追加到缓冲区
                lock (_receiveBuffer) {
                    for (int i = 0; i < bytesRead; i++) {
                        _receiveBuffer.Add(_tempBuffer[i]);
                    }
                }

                // 处理所有完整的包
                ProcessPackets();
            }
        } catch (OperationCanceledException) {
            // 正常取消
        } catch (Exception ex) {
            Debug.LogError($"[NetworkManager] 接收异常: {ex.Message}");
        }

        if (!token.IsCancellationRequested) {
            Disconnect();
        }
    }

    /// <summary>
    /// 处理缓冲区中的完整数据包
    /// </summary>
    private void ProcessPackets() {
        lock (_receiveBuffer) {
            while (true) {
                // 至少需要4字节包头长度
                if (_receiveBuffer.Count < PacketDefine.PacketLengthSize)
                    break;

                // 读取包体长度
                byte[] lengthBytes = _receiveBuffer.GetRange(0, PacketDefine.PacketLengthSize).ToArray();
                int bodyLength = BitConverter.ToInt32(lengthBytes, 0);

                // 完整包大小 = 包长度字段 + 包体长度
                int packetSize = PacketDefine.PacketLengthSize + bodyLength;

                // 检查是否收齐了一个完整的包
                if (_receiveBuffer.Count < packetSize)
                    break;

                // 提取完整包数据（包括包长度字段）
                byte[] packetData = _receiveBuffer.GetRange(0, packetSize).ToArray();
                _receiveBuffer.RemoveRange(0, packetSize);

                // 解析并分发
                try {
                    DispatchPacket(packetData);
                } catch (Exception ex) {
                    Debug.LogError($"[NetworkManager] 消息分发异常: {ex.Message}");
                }
            }
        }
    }

    /// <summary>
    /// 分发数据包到对应的处理器
    /// </summary>
    private void DispatchPacket(byte[] packetData) {
        var reader = new PacketReader(packetData.AsSpan());

        // 跳过包长度（已经读取过）
        reader.ReadPacketLength();

        // 读取 Opcode
        ushort opcode = reader.ReadOpcode();

        // 读取 RpcId
        uint rpcId = reader.ReadRpcID();

        // 读取包体
        byte[] body = reader.ReadBody().ToArray();

        Debug.Log($"[NetworkManager] 收到消息 Opcode={opcode}, RpcId={rpcId}, BodySize={body.Length}");

        // 查找处理器并在主线程执行
        if (_messageHandlers.TryGetValue(opcode, out var handler)) {
            MainThreadDispatcher.Execute(() => handler.Invoke(body));
        } else {
            Debug.LogWarning($"[NetworkManager] 未注册的 Opcode: {opcode}");
        }
    }

    /// <summary>
    /// 便捷方法：发送登录请求
    /// </summary>
    public void SendLogin(long account, long password) {
        var request = new C2G_LoginRequest {
            Account = account,
            Password = password
        };

        Send(Opcode.C2G_LoginRequest, request);
    }

    /// <summary>
    /// 便捷方法：发送 Echo 消息
    /// </summary>
    public void SendEcho(string content) {
        var request = new C2G_EchoMessage {
            Content = content
        };

        Send(Opcode.C2G_EchoMessage, request);
    }
}