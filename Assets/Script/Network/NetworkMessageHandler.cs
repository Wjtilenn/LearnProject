using System;
using MemoryPack;
using NetworkProtocol;
using UnityEngine;

/// <summary>
/// 网络消息处理器 - 绑定 Opcode 对应的消息反序列化和回调
/// </summary>
public class NetworkMessageHandler : MonoBehaviour {
    private void Start() {
        RegisterHandlers();
    }

    private void OnDestroy() {
        UnregisterHandlers();
    }

    /// <summary>
    /// 注册所有消息处理器
    /// </summary>
    private void RegisterHandlers() {
        if (NetworkManager.Instance == null) {
            Debug.LogError("[NetworkMessageHandler] NetworkManager 未初始化");
            return;
        }

        NetworkManager.Instance.RegisterHandler(Opcode.G2C_LoginResponse, OnLoginResponse);
        NetworkManager.Instance.RegisterHandler(Opcode.G2C_EchoMessage, OnEchoMessage);

        Debug.Log("[NetworkMessageHandler] 消息处理器注册完成");
    }

    /// <summary>
    /// 取消注册所有消息处理器
    /// </summary>
    private void UnregisterHandlers() {
        if (NetworkManager.Instance == null) return;

        NetworkManager.Instance.UnregisterHandler(Opcode.G2C_LoginResponse);
        NetworkManager.Instance.UnregisterHandler(Opcode.G2C_EchoMessage);

        Debug.Log("[NetworkMessageHandler] 消息处理器已取消注册");
    }

    /// <summary>
    /// 处理登录响应
    /// </summary>
    private void OnLoginResponse(byte[] body) {
        try {
            var response = MemoryPackSerializer.Deserialize<G2C_LoginResponse>(body);

            if (response == null) {
                Debug.LogError("[NetworkMessageHandler] 登录响应反序列化失败");
                return;
            }

            if (response.ErrorCode == 0) {
                Debug.Log($"[NetworkMessageHandler] 登录成功! PlayerID = {response.PlayerID}");
                // TODO: 登录成功后的逻辑，如进入游戏场景
            } else {
                Debug.LogError($"[NetworkMessageHandler] 登录失败: ErrorCode={response.ErrorCode}, Message={response.ErrorMessage}");
                // TODO: 登录失败处理
            }
        } catch (Exception ex) {
            Debug.LogError($"[NetworkMessageHandler] 处理登录响应异常: {ex.Message}");
        }
    }

    /// <summary>
    /// 处理 Echo 响应（服务器回显消息）
    /// </summary>
    private void OnEchoMessage(byte[] body) {
        try {
            var response = MemoryPackSerializer.Deserialize<G2C_EchoMessage>(body);

            if (response == null) {
                Debug.LogError("[NetworkMessageHandler] Echo 响应反序列化失败");
                return;
            }

            Debug.Log($"[NetworkMessageHandler] 收到 Echo 回复: {response.Content}");
        } catch (Exception ex) {
            Debug.LogError($"[NetworkMessageHandler] 处理 Echo 响应异常: {ex.Message}");
        }
    }
}