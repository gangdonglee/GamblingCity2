using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class UIManager
{
    int _order = 10;
    int _toastOrder = 500;

    Stack<UI_Popup> _popupStack = new Stack<UI_Popup>();
    Stack<UI_Toast> _toastStack = new Stack<UI_Toast>();
    UI_Scene _sceneUI;

    public UI_Scene SceneUI => _sceneUI;

    public event Action<int> OnTimeScaleChanged;

    public GameObject Root
    {
        get
        {
            GameObject root = GameObject.Find("@UI_Root");
            if (root == null)
                root = new GameObject { name = "@UI_Root" };
            return root;
        }
    }

    public void SetCanvas(GameObject go, bool sort = true, int sortOrder = 0, bool isToast = false)
    {
        Canvas canvas = Util.GetOrAddComponent<Canvas>(go);
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;

        CanvasScaler cs = go.GetOrAddComponent<CanvasScaler>();
        cs.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        cs.referenceResolution = new Vector2(1920, 1080); // 기획서: 1920x1080

        go.GetOrAddComponent<GraphicRaycaster>();

        if (isToast)
        {
            _toastOrder++;
            canvas.sortingOrder = _toastOrder;
        }
        else if (sort)
        {
            canvas.sortingOrder = _order++;
        }
        else
        {
            canvas.sortingOrder = sortOrder;
        }
    }

    public T MakeWorldSpaceUI<T>(Transform parent = null, string name = null) where T : UI_Base
    {
        if (string.IsNullOrEmpty(name)) name = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(name);
        if (parent != null) go.transform.SetParent(parent);

        Canvas canvas = go.GetOrAddComponent<Canvas>();
        canvas.renderMode = RenderMode.WorldSpace;
        canvas.worldCamera = Camera.main;

        return Util.GetOrAddComponent<T>(go);
    }

    public T MakeSubItem<T>(Transform parent = null, string name = null, bool pooling = true) where T : UI_Base
    {
        if (string.IsNullOrEmpty(name)) name = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(name, parent, pooling);
        go.transform.SetParent(parent);
        return Util.GetOrAddComponent<T>(go);
    }

    public T ShowSceneUI<T>(string name = null) where T : UI_Scene
    {
        if (string.IsNullOrEmpty(name)) name = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(name);
        T sceneUI = Util.GetOrAddComponent<T>(go);
        _sceneUI = sceneUI;

        go.transform.SetParent(Root.transform);
        return sceneUI;
    }

    public T ShowPopupUI<T>(string name = null) where T : UI_Popup
    {
        if (string.IsNullOrEmpty(name)) name = typeof(T).Name;

        GameObject go = Managers.Resource.Instantiate(name);
        T popup = Util.GetOrAddComponent<T>(go);
        _popupStack.Push(popup);
        go.transform.SetParent(Root.transform);

        RefreshTimeScale();
        return popup;
    }

    public void ClosePopupUI(UI_Popup popup)
    {
        if (_popupStack.Count == 0) return;
        if (_popupStack.Peek() != popup)
        {
            Debug.Log("[UIManager] Close Popup Failed (not top)");
            return;
        }
        ClosePopupUI();
    }

    public void ClosePopupUI()
    {
        if (_popupStack.Count == 0) return;

        UI_Popup popup = _popupStack.Pop();
        Managers.Resource.Destroy(popup.gameObject);
        _order--;
        RefreshTimeScale();
    }

    public void CloseAllPopupUI()
    {
        while (_popupStack.Count > 0) ClosePopupUI();
    }

    public int PopupCount => _popupStack.Count;

    public UI_Toast ShowToast(string msg, Define.EUIToastColor color = Define.EUIToastColor.Black, float duration = 1.5f)
    {
        string name = typeof(UI_Toast).Name;
        GameObject go = Managers.Resource.Instantiate(name, pooling: true);
        UI_Toast toast = Util.GetOrAddComponent<UI_Toast>(go);
        toast.SetInfo(msg, color);
        _toastStack.Push(toast);
        go.transform.SetParent(Root.transform);

        CoroutineManager.StartCoroutine(CoCloseToastUI(duration));
        return toast;
    }

    IEnumerator CoCloseToastUI(float delay)
    {
        yield return new WaitForSeconds(delay);
        CloseToastUI();
    }

    public void CloseToastUI()
    {
        if (_toastStack.Count == 0) return;
        UI_Toast toast = _toastStack.Pop();
        Managers.Resource.Destroy(toast.gameObject);
        _toastOrder--;
    }

    public void Clear()
    {
        CloseAllPopupUI();
        Time.timeScale = 1f;
        _sceneUI = null;
    }

    public void RefreshTimeScale()
    {
        if (Managers.Scene.CurrentScene == null) return;

        // 게임 씬에서 팝업이 열려 있으면 일시정지
        Time.timeScale = (_popupStack.Count > 0 && Managers.Game.IsInGameScene) ? 0f : 1f;
        OnTimeScaleChanged?.Invoke((int)Time.timeScale);
    }
}
