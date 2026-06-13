using UnityEngine;

/// <summary>
/// 游戏入口 - 负责初始化网络连接等
/// </summary>
public class GameEntry : MonoBehaviour {
    [Header("服务器地址")]
    [SerializeField] private string _host = "127.0.0.1";
    [SerializeField] private int _port = 8349;

    /// <summary>
    /// 是否在启动时自动连接
    /// </summary>
    [SerializeField] private bool _autoConnect = true;

    private async void Start() {
        // 初始化 NetworkManager（挂在场景中确保单例）
        var networkGo = new GameObject("[NetworkManager]");
        networkGo.AddComponent<NetworkManager>();
        networkGo.AddComponent<NetworkMessageHandler>();

        if (_autoConnect) {
            Debug.Log("[GameEntry] 自动连接服务器...");
            await NetworkManager.Instance.ConnectAsync(_host, _port);

            if (NetworkManager.Instance.IsConnected) {
                // 发送登录请求测试
                NetworkManager.Instance.SendLogin(10001, 123456);

                // 发送 Echo 消息测试
                NetworkManager.Instance.SendEcho("Hello Server! 这是一条 Echo 消息");
            }
        }
    }

    /// <summary>
    /// UI 按钮调用：手动连接
    /// </summary>
    public async void OnConnectButtonClick() {
        Debug.Log("[GameEntry] 手动连接服务器...");
        await NetworkManager.Instance.ConnectAsync(_host, _port);
    }

    /// <summary>
    /// UI 按钮调用：发送登录请求
    /// </summary>
    public void OnLoginButtonClick() {
        if (!NetworkManager.Instance.IsConnected) {
            Debug.LogWarning("[GameEntry] 未连接，无法发送登录请求");
            return;
        }

        NetworkManager.Instance.SendLogin(10001, 123456);
    }

    /// <summary>
    /// UI 按钮调用：发送 Echo 消息
    /// </summary>
    public void OnEchoButtonClick() {
        if (!NetworkManager.Instance.IsConnected) {
            Debug.LogWarning("[GameEntry] 未连接，无法发送 Echo 消息");
            return;
        }

        NetworkManager.Instance.SendEcho("Hello from Unity!");
    }

    /// <summary>
    /// UI 按钮调用：断开连接
    /// </summary>
    public void OnDisconnectButtonClick() {
        NetworkManager.Instance.Disconnect();
    }
}