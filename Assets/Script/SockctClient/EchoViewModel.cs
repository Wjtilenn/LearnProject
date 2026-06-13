using System.Net.Sockets;
using System.Text;
using CommunityToolkit.Mvvm.ComponentModel;

public partial class EchoViewModel : BaseViewState {

    private const string IP = "127.0.0.1";
    private const int Host = 8888;

    [ObservableProperty]
    private string message;

    [ObservableProperty]
    private string receiveText;

    Socket socket;

    public EchoViewModel() {
        socket = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
    }

    public void Connet() {
        socket.Connect(IP, Host);
    }

    public void Send() {
        byte[] sendBytes = Encoding.Default.GetBytes(Message);
        socket.Send(sendBytes);

        byte[] readBuff = new byte[1024];
        int count = socket.Receive(readBuff);
        ReceiveText = Encoding.Default.GetString(readBuff, 0, count);
        
        socket.Close();
    }

}