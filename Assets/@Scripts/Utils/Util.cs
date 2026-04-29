using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

public static class Util
{
    static readonly Dictionary<Type, Array> s_enumDict = new Dictionary<Type, Array>();

    public static T GetOrAddComponent<T>(GameObject go) where T : Component
    {
        T component = go.GetComponent<T>();
        if (component == null)
            component = go.AddComponent<T>();
        return component;
    }

    public static GameObject FindChild(GameObject go, string name = null, bool recursive = false)
    {
        Transform t = FindChild<Transform>(go, name, recursive);
        return t == null ? null : t.gameObject;
    }

    public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : UnityEngine.Object
    {
        if (go == null) return null;

        if (recursive == false)
        {
            for (int i = 0; i < go.transform.childCount; i++)
            {
                Transform t = go.transform.GetChild(i);
                if (string.IsNullOrEmpty(name) || t.name == name)
                {
                    T component = t.GetComponent<T>();
                    if (component != null)
                        return component;
                }
            }
        }
        else
        {
            foreach (T component in go.GetComponentsInChildren<T>(true))
            {
                if (string.IsNullOrEmpty(name) || component.name == name)
                    return component;
            }
        }
        return null;
    }

    public static Color HexToColor(string hex)
    {
        if (string.IsNullOrEmpty(hex)) return Color.white;
        if (hex[0] != '#') hex = "#" + hex;
        ColorUtility.TryParseHtmlString(hex, out Color c);
        return c;
    }

    public static T ParseEnum<T>(string value) where T : struct, Enum
    {
        return (T)Enum.Parse(typeof(T), value, true);
    }

    public static T GetRandomEnumValue<T>() where T : struct, Enum
    {
        Type t = typeof(T);
        if (s_enumDict.ContainsKey(t) == false)
            s_enumDict[t] = Enum.GetValues(t);

        Array values = s_enumDict[t];
        int idx = Random.Range(0, values.Length);
        return (T)values.GetValue(idx);
    }

    /// <summary>
    /// 확률 가중치 배열에서 인덱스 하나를 뽑는다. 합이 1이 아니어도 동작.
    /// </summary>
    public static int PickWeightedIndex(IList<float> weights)
    {
        float total = 0f;
        for (int i = 0; i < weights.Count; i++) total += weights[i];
        if (total <= 0f) return 0;

        float roll = Random.value * total;
        float acc = 0f;
        for (int i = 0; i < weights.Count; i++)
        {
            acc += weights[i];
            if (roll <= acc) return i;
        }
        return weights.Count - 1;
    }

    /// <summary>
    /// 도박도시 명성도 수치 → 등급(♣♥◆♠) 변환.
    /// </summary>
    public static Define.EFameGrade GetFameGrade(int fame)
    {
        if (fame <= Define.FAME_CLUB_MAX)    return Define.EFameGrade.Club;
        if (fame <= Define.FAME_HEART_MAX)   return Define.EFameGrade.Heart;
        if (fame <= Define.FAME_DIAMOND_MAX) return Define.EFameGrade.Diamond;
        return Define.EFameGrade.Spade;
    }

    /// <summary>
    /// 명성도 게이지(0~99) 환산. ♠ 등급의 399 이상은 99로 캡.
    /// </summary>
    public static int GetFameGaugeValue(int fame)
    {
        Define.EFameGrade grade = GetFameGrade(fame);
        switch (grade)
        {
            case Define.EFameGrade.Club:    return Mathf.Clamp(fame, 0, 99);
            case Define.EFameGrade.Heart:   return Mathf.Clamp(fame - 100, 0, 99);
            case Define.EFameGrade.Diamond: return Mathf.Clamp(fame - 200, 0, 99);
            case Define.EFameGrade.Spade:
                if (fame >= Define.FAME_SPADE_CAP) return 99;
                return Mathf.Clamp(fame - 300, 0, 99);
        }
        return 0;
    }

    /// <summary>
    /// 도박장 난이도에 필요한 최소 소지금.
    /// </summary>
    public static int GetMinMoneyForDifficulty(Define.EGamblingDifficulty diff)
    {
        switch (diff)
        {
            case Define.EGamblingDifficulty.Easy:   return Define.MIN_MONEY_LOW;
            case Define.EGamblingDifficulty.Normal: return Define.MIN_MONEY_MID;
            case Define.EGamblingDifficulty.Hard:   return Define.MIN_MONEY_HIGH;
            case Define.EGamblingDifficulty.Free:   return 0;
        }
        return 0;
    }

    public static string FormatMoney(long amount)
    {
        return $"${amount:N0}";
    }
}
