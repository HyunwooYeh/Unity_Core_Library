using UnityEngine;

public class SingletonBehaviour<T> : MonoBehaviour where T : SingletonBehaviour<T>
{
    protected bool IsDestroyOnLoad = false;
    protected static T Instance;

    public static T instance => Instance;

    private void Awake() => Init();

    protected virtual void OnDestroy() => Dispose();
    
    // 삭제 추가 작업 필요시 Dispose 에서
    protected virtual void Dispose() => Instance = null;


    protected virtual void Init()
    {
        if (!Instance)
        {
            Instance = this as T;
            if (!IsDestroyOnLoad)
                DontDestroyOnLoad(this);
        }
        else
            Destroy(gameObject);
    }
    
}
