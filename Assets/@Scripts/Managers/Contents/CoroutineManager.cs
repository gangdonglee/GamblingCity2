using System.Collections;
using UnityEngine;

public class CoroutineManager : MonoBehaviour
{
    static CoroutineManager s_instance;
    static CoroutineManager Instance
    {
        get
        {
            if (s_instance == null)
            {
                GameObject go = GameObject.Find("@CoroutineRunner");
                if (go == null)
                {
                    go = new GameObject { name = "@CoroutineRunner" };
                    DontDestroyOnLoad(go);
                }
                s_instance = go.GetComponent<CoroutineManager>();
                if (s_instance == null) s_instance = go.AddComponent<CoroutineManager>();
            }
            return s_instance;
        }
    }

    public new static Coroutine StartCoroutine(IEnumerator routine) => Instance.RunRoutine(routine);

    public static void StopCoroutineSafe(Coroutine co)
    {
        if (co != null) Instance.StopCoroutine(co);
    }

    Coroutine RunRoutine(IEnumerator routine) => base.StartCoroutine(routine);
}
