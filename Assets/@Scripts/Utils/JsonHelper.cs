using System;
using System.Collections.Generic;
using UnityEngine;

// Unity JsonUtility는 최상위 배열을 직렬화 못하므로 래퍼로 우회.
public static class JsonHelper
{
    [Serializable]
    private class Wrapper<T>
    {
        public List<T> items;
    }

    public static string ToJson<T>(List<T> list, bool prettyPrint = true)
    {
        var wrapper = new Wrapper<T> { items = list };
        return JsonUtility.ToJson(wrapper, prettyPrint);
    }

    public static List<T> FromJson<T>(string json)
    {
        if (string.IsNullOrEmpty(json)) return new List<T>();
        var wrapper = JsonUtility.FromJson<Wrapper<T>>(json);
        return wrapper?.items ?? new List<T>();
    }
}
