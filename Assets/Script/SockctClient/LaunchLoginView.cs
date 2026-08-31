using System;
using System.Net.Sockets;
using UI;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class LaunchLoginView : BaseView {
    [Header("连接")]
    [SerializeField] private Button btn_connect;
    [SerializeField] private string host = "127.0.0.1";
    [SerializeField] private int port = 8888;

    private Socket socket;

    public override void OnViewAwake() {
        btn_connect?.onClick.AddListener(Connect);
    }

    public override void OnViewDestroy() {
        btn_connect?.onClick.RemoveListener(Connect);
        CloseSocket();
    }

    private void Connect() {
        if (socket != null)
            return;

        SetConnectButtonInteractable(false);

        try {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            socket.BeginConnect(host, port, ConnectCallback, socket);
        } catch (Exception ex) {
            Debug.LogException(ex);
            CloseSocket();
            SetConnectButtonInteractable(true);
        }
    }

    private void ConnectCallback(IAsyncResult ar) {
        try {
            var client = ar.AsyncState as Socket;
            client.EndConnect(ar);

            MainThreadDispatcher.Execute(() => {
                Debug.Log("Socket Connect Succ");
                SceneManager.LoadScene("Common", LoadSceneMode.Single);
            });
        } catch (Exception ex) {
            MainThreadDispatcher.Execute(() => {
                Debug.LogException(ex);
                CloseSocket();
                SetConnectButtonInteractable(true);
            });
        }
    }

    private void SetConnectButtonInteractable(bool interactable) {
        if (btn_connect != null)
            btn_connect.interactable = interactable;
    }

    private void CloseSocket() {
        socket?.Close();
        socket?.Dispose();
        socket = null;
    }
}
