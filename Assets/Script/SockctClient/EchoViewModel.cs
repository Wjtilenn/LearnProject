using System;
using System.Net.Sockets;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;
using UI;
using UnityEngine;

public partial class EchoViewModel : BaseViewState {

    private const string IP = "127.0.0.1";
    private const int Host = 8888;

    [ObservableProperty]
    private string message;

    [ObservableProperty]
    private string receiveText;

    Socket socket;
    byte[] readBuff = new byte[1024];

    public EchoViewModel() {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    }

    public void Connect() {
        socket.BeginConnect(IP, Host, ConnectCallback, socket);
    }

    public void ConnectCallback(IAsyncResult ar) {
        try {
            Socket socket = ar.AsyncState as Socket;
            socket.EndConnect(ar);
            Debug.Log("Socket Connect Succ");

            socket.BeginReceive(readBuff, 0, 1024, 0, ReceiveCallback, socket);

        } catch (SocketException ex) {
            Debug.LogException(ex);
        }
    }

    public void ReceiveCallback(IAsyncResult ar) {
        try {
            Socket socket = ar.AsyncState as Socket;
            int count = socket.EndReceive(ar);
            ReceiveText = Encoding.Default.GetString(readBuff, 0, count);

            socket.BeginReceive(readBuff, 0, 1024, 0, ReceiveCallback, socket);
        } catch (SocketException ex) {
            Debug.LogException(ex);
        }
    }

    public void Send() {
        byte[] sendBytes = Encoding.Default.GetBytes(Message);
        socket.Send(sendBytes);
    }

}