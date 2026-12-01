using UnityEngine;

public class Singleton<T> : MonoBehaviour where T:Singleton<T>
{
    public static T Instance { get; private set; }

    public static void DestroyInstance()
    {
        if (Instance == null)
        {
            return;
        }

        var instance = Instance;
        Instance = null;
        Destroy(instance.gameObject);
    }

    protected virtual void Awake()
    {
        if (Instance==null)
        {
            Instance = (T) this;
            DontDestroyOnLoad(gameObject);
            OnInit();
        }
        else if (Instance != this)
        {
            Destroy(gameObject);
        }
    }

    protected virtual void OnInit()
    {

    }

    protected virtual void OnDestroy()
    {
        if (Instance == this)
        {
            Instance = null;
        }
    }
}
