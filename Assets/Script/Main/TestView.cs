using UnityEngine;
using UnityEngine.UI;

public class TestView : MonoBehaviour {
    
    [SerializeField] Button btn_send;
    [SerializeField] InputField input_text;


    void Awake() {
        btn_send?.onClick.AddListener(SendMessage);
    }

    void SendMessage() {
        Debug.Log($"发送消息 {input_text.text}");
        NetworkManager.Instance.SendEcho(input_text.text);   
    }

}