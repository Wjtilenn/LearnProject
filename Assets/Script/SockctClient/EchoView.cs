using System;
using System.Collections;
using System.Net.Sockets;
using System.Text;
using UnityEngine;
using UnityEngine.UI;

public class EchoView : MonoBehaviour {
    [Header("连接")]
    [SerializeField] string IP;
    [SerializeField] int Host;
    [SerializeField] Button btn_connet;
    [Header("消息")]
    [SerializeField] InputField input_message;
    [SerializeField] Text txt_receive;
    [SerializeField] Button btn_send;
    [SerializeField] Text txt_sendState;
    
    private Socket socket;


    void Start() {
        btn_connet.onClick.AddListener(Connection);
        btn_send.onClick.AddListener(Send);    
    }

    void OnDestroy() {
        btn_connet.onClick.RemoveAllListeners();
        btn_send.onClick.RemoveAllListeners();
    }

    void Connection() {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        socket.Connect(IP, Host);
        txt_sendState.text = "已连接";
    }

    void Send() {
        string sendStr = input_message.text;
        byte[] sendBytes = Encoding.Default.GetBytes(sendStr);
        socket.Send(sendBytes);

        byte[] readBuff = new byte[1024];
        int count = socket.Receive(readBuff);
        string recvStr = Encoding.Default.GetString(readBuff, 0, count);
        txt_receive.text = recvStr;

        socket.Close();
        txt_sendState.text = "断开连接";
    }


}