using System;
using System.Collections.Generic;
using UnityEngine;

/// <summary>
/// 主线程调度器 - 将网络回调等跨线程操作调度到 Unity 主线程执行
/// </summary>
public class MainThreadDispatcher : MonoBehaviour {
    private static MainThreadDispatcher _instance;
    private static MainThreadDispatcher Instance {
        get {
            if (_instance == null) {
                var go = new GameObject("[MainThreadDispatcher]");
                _instance = go.AddComponent<MainThreadDispatcher>();
                DontDestroyOnLoad(go);
            }
            return _instance;
        }
    }

    private readonly Queue<Action> _actionQueue = new Queue<Action>();
    private readonly object _lock = new object();

    private void Update() {
        lock (_lock) {
            while (_actionQueue.Count > 0) {
                try {
                    _actionQueue.Dequeue()?.Invoke();
                } catch (Exception ex) {
                    Debug.LogError($"[MainThreadDispatcher] 执行回调异常: {ex.Message}");
                }
            }
        }
    }

    /// <summary>
    /// 将 Action 调度到主线程执行
    /// </summary>
    public static void Execute(Action action) {
        if (action == null) return;

        lock (Instance._lock) {
            Instance._actionQueue.Enqueue(action);
        }
    }
}
