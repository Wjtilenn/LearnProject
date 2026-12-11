using CommunityToolkit.Mvvm.ComponentModel;
using Loxodon.Framework.Binding;
using UnityEngine;
using UnityEngine.UI;

public partial class TestItemViewModel : ObservableObject {
    [ObservableProperty]
    private bool isShow;

    public TestItemViewModel() {

    }

}

public class TestItemView : MonoBehaviour {

    void Awake() {
        Debug.Log("TestItemView Awake");
        // BindingSet();
    }

    void BindingSet() {
        var bindingSet = this.CreateBindingSet<TestItemView, TestItemViewModel>();
        bindingSet.Bind(gameObject).For(v => v.activeSelf).To(vm => vm.IsShow);
        bindingSet.Build();
    }

}