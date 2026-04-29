using UnityEngine;
using static Define;

public class BaseController : MonoBehaviour
{
    public EObjectType ObjectType { get; protected set; }
    public long ObjectId { get; set; }

    bool _init = false;

    protected virtual void Awake()
    {
        Init();
    }

    public virtual bool Init()
    {
        if (_init) return false;
        _init = true;
        return true;
    }

    protected virtual void OnDisable() { }
}
