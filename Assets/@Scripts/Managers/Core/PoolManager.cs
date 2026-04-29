using System.Collections.Generic;
using UnityEngine;

public class PoolManager
{
    class Pool
    {
        public GameObject Prefab { get; private set; }
        public Transform Root { get; set; }

        readonly Stack<GameObject> _stack = new Stack<GameObject>();

        public void Init(GameObject prefab, int count = 5)
        {
            Prefab = prefab;
            Root = new GameObject($"@Pool_{prefab.name}").transform;

            for (int i = 0; i < count; i++)
                Push(Create());
        }

        GameObject Create()
        {
            GameObject go = Object.Instantiate(Prefab);
            go.name = Prefab.name;
            return go;
        }

        public void Push(GameObject go)
        {
            if (go == null) return;
            go.transform.SetParent(Root);
            go.SetActive(false);
            _stack.Push(go);
        }

        public GameObject Pop(Transform parent)
        {
            GameObject go = _stack.Count > 0 ? _stack.Pop() : Create();
            go.SetActive(true);
            go.transform.SetParent(parent);
            return go;
        }
    }

    Dictionary<string, Pool> _pools = new Dictionary<string, Pool>();
    Transform _root;

    public Transform Root
    {
        get
        {
            if (_root == null)
            {
                GameObject go = GameObject.Find("@PoolRoot");
                if (go == null)
                {
                    go = new GameObject { name = "@PoolRoot" };
                    Object.DontDestroyOnLoad(go);
                }
                _root = go.transform;
            }
            return _root;
        }
    }

    public void CreatePool(GameObject prefab, int count = 5)
    {
        if (_pools.ContainsKey(prefab.name)) return;

        Pool pool = new Pool();
        pool.Init(prefab, count);
        pool.Root.SetParent(Root);
        _pools.Add(prefab.name, pool);
    }

    public bool Push(GameObject go)
    {
        if (_pools.TryGetValue(go.name, out Pool pool) == false)
            return false;

        pool.Push(go);
        return true;
    }

    public GameObject Pop(GameObject prefab, Transform parent = null)
    {
        if (_pools.TryGetValue(prefab.name, out Pool pool) == false)
            CreatePool(prefab);

        return _pools[prefab.name].Pop(parent);
    }

    public void Clear()
    {
        foreach (Transform child in Root)
            Object.Destroy(child.gameObject);

        _pools.Clear();
        _root = null;
    }
}
