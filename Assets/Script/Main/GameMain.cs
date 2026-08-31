using Loxodon.Framework.Binding;
using Loxodon.Framework.Binding.Binders;
using Loxodon.Framework.Contexts;
using UnityEngine;

public sealed class GameMain : MonoBehaviour
{
    private static bool initialized;
    private static BindingServiceBundle bindingServiceBundle;

    [SerializeField]
    private bool dontDestroyOnLoad = true;

    private void Awake()
    {
        if (dontDestroyOnLoad)
            DontDestroyOnLoad(gameObject);

        InitializeFramework();
    }

    public static void InitializeFramework()
    {
        if (initialized)
            return;

        var applicationContext = Context.GetApplicationContext();
        if (applicationContext == null)
        {
            applicationContext = new ApplicationContext();
            Context.SetApplicationContext(applicationContext);
        }

        var container = applicationContext.GetContainer();

        if (applicationContext.GetService<IBinder>() == null)
        {
            bindingServiceBundle = new BindingServiceBundle(container);
            bindingServiceBundle.Start();
        }

        if (applicationContext.GetService<Loxodon.Framework.Messaging.IMessenger>() == null)
        {
            container.Register<Loxodon.Framework.Messaging.IMessenger>(Loxodon.Framework.Messaging.Messenger.Default);
        }

        initialized = true;
        Debug.Log("[GameMain] UIFramework services initialized.");
    }
}
