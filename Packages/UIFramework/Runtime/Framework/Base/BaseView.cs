using System;
using Loxodon.Framework.Binding;
using Loxodon.Framework.Binding.Builder;
using UnityEngine;

namespace UI {
    public enum ViewMode {
        MainView,
        SubView,
    }

    public abstract class BaseView : MonoBehaviour {
        [SerializeField]
        private ViewMode viewMode = ViewMode.MainView;

        public ViewMode ViewMode => viewMode;

        public BaseViewState State { get; private set; }

        public bool IsVisible => gameObject.activeSelf;

        protected void Awake() {
            if (viewMode == ViewMode.MainView) {
                State = OnCreateViewModel();
            }
            OnViewAwake();
        }

        protected void Start() {
            OnViewStart();
        }

        protected void OnDestroy() {
            OnViewDestroy();
        }

        protected virtual BaseViewState OnCreateViewModel() {
            return new BaseViewState();
        }

        public virtual void Show() {
            gameObject.SetActive(true);
            OnShow();
        }

        public virtual void Hide() {
            OnHide();
            gameObject.SetActive(false);
        }

        protected virtual void OnShow() {
            
        }

        protected virtual void OnHide() {
            
        }

        public virtual void OnViewAwake() {

        }

        public virtual void OnViewStart() {

        }

        public virtual void OnViewDestroy() {

        }
    }

}
