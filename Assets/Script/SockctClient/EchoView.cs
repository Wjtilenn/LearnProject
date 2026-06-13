using System;
using System.Collections;
using System.Net.Sockets;
using System.Text;
using Loxodon.Framework.Binding;
using UI;
using UnityEngine;
using UnityEngine.UI;

public class EchoView : BaseView {
    [Header("连接")]
    [SerializeField] Button btn_connet;
    [Header("消息")]
    [SerializeField] InputField input_message;
    [SerializeField] Text txt_receive;
    [SerializeField] Button btn_send;
    [SerializeField] Text txt_sendState;

    protected override BaseViewState OnCreateViewModel() {
        return new EchoViewModel();
    }

    public override void OnViewAwake() {
        BindingSet();
    }

    void BindingSet() {
        var vm = State as EchoViewModel;
        var bindingSet = this.CreateBindingSet<EchoView, EchoViewModel>(vm);
        bindingSet.Bind(btn_connet).For(v => v.onClick).To(vm => vm.Connet);

        bindingSet.Bind(input_message).For(v => v.text, v => v.onValueChanged).To(vm => vm.Message);
        bindingSet.Bind(txt_receive).For(v => v.text).To(vm => vm.ReceiveText);
        bindingSet.Bind(btn_send).For(v => v.onClick).To(vm => vm.Send);

        bindingSet.Build();
    }

}