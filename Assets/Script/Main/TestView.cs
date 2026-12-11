using UnityEngine;
using UnityEngine.UI;

public class TestView : MonoBehaviour {
    
    [SerializeField] Button btn_send;
    [SerializeField] InputField input_text;


    void Awake() {
        Debug.Log("TestView Begin Awake");
        gameObject.AddComponent<TestItemView>();
        Debug.Log("TestView Begin Awake");
    }

    void SendMessage() {
        Debug.Log($"发送消息 {input_text.text}");
        NetworkManager.Instance.SendEcho(input_text.text);   
    }

}