using UnityEngine;
using UnityEngine.EventSystems;
using static Define;

public abstract class BaseScene : MonoBehaviour
{
    public EScene SceneType { get; protected set; } = EScene.Unknown;

    void Awake()
    {
        Init();
    }

    protected virtual void Init()
    {
        Managers.Init();
        Managers.Scene.RegisterScene(this);

        var es = Object.FindObjectOfType<EventSystem>();
        if (es == null)
            Util.GetOrAddComponent<EventSystem>(new GameObject { name = "@EventSystem" });
    }

    public abstract void Clear();
}
