using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using Object = UnityEngine.Object;

public class ResourceManager
{
    Dictionary<string, Object> _resources = new Dictionary<string, Object>();

    #region Sync Load

    // Addressables는 키 미존재 시 InvalidKeyException + 빨간 에러를 강제 출력하므로,
    // 호출 전에 LoadResourceLocations로 사전 확인하면 조용히 skip 가능.
    public bool HasAsset<T>(string key) where T : Object
    {
        try
        {
            var op = Addressables.LoadResourceLocationsAsync(key, typeof(T));
            var locations = op.WaitForCompletion();
            bool exists = locations != null && locations.Count > 0;
            Addressables.Release(op);
            return exists;
        }
        catch
        {
            return false;
        }
    }

    public T Load<T>(string key) where T : Object
    {
        if (_resources.TryGetValue(key, out Object resource))
            return resource as T;

        if (typeof(T) == typeof(Sprite))
        {
            string spriteKey = key + ".sprite";
            if (_resources.TryGetValue(spriteKey, out Object sprite))
                return sprite as T;
        }

        // 캐시 미스 시 Addressables 동기 로드 (WaitForCompletion은 메인 스레드 블록).
        // 정상 부팅 흐름은 LoadingScene에서 LoadAllAsync로 사전 로드하는 것을 권장.
        try
        {
            var handle = Addressables.LoadAssetAsync<T>(key);
            T loaded = handle.WaitForCompletion();
            if (loaded != null)
                _resources[key] = loaded;
            return loaded;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    public GameObject Instantiate(string key, Transform parent = null, bool pooling = false)
    {
        GameObject prefab = Load<GameObject>(key);
        if (prefab == null)
        {
            Debug.LogError($"[ResourceManager] Failed to load prefab : {key}");
            return null;
        }

        if (pooling)
            return Managers.Pool.Pop(prefab, parent);

        GameObject go = Object.Instantiate(prefab, parent);
        go.name = prefab.name;
        return go;
    }

    public void Destroy(GameObject go)
    {
        if (go == null) return;
        if (Managers.Pool.Push(go)) return;
        Object.Destroy(go);
    }

    #endregion

    #region Addressables

    public void LoadAsync<T>(string key, Action<T> callback = null) where T : Object
    {
        string loadKey = key;
        if (key.Contains(".sprite"))
            loadKey = $"{key}[{key.Replace(".sprite", "")}]";

        var op = Addressables.LoadAssetAsync<T>(loadKey);
        op.Completed += handle =>
        {
            if (_resources.ContainsKey(key) == false)
                _resources.Add(key, handle.Result);

            callback?.Invoke(handle.Result);
        };
    }

    public void LoadAllAsync<T>(string label, Action<string, int, int> callback) where T : Object
    {
        var op = Addressables.LoadResourceLocationsAsync(label, typeof(T));
        op.Completed += handle =>
        {
            int loaded = 0;
            int total = handle.Result.Count;

            foreach (var loc in handle.Result)
            {
                if (loc.PrimaryKey.Contains(".sprite"))
                {
                    LoadAsync<Sprite>(loc.PrimaryKey, _ =>
                    {
                        loaded++;
                        callback?.Invoke(loc.PrimaryKey, loaded, total);
                    });
                }
                else
                {
                    LoadAsync<T>(loc.PrimaryKey, _ =>
                    {
                        loaded++;
                        callback?.Invoke(loc.PrimaryKey, loaded, total);
                    });
                }
            }
        };
    }

    public void Clear()
    {
        _resources.Clear();
    }

    #endregion
}
