using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;
using Object = UnityEngine.Object;

public abstract class UI_Base : MonoBehaviour
{
    protected Dictionary<Type, Object[]> _objects = new Dictionary<Type, Object[]>();
    protected bool _init = false;

    protected virtual void Awake()  { Init(); }
    protected virtual void Start()  { }

    public virtual bool Init()
    {
        if (_init) return false;
        _init = true;
        return true;
    }

    protected void Bind<T>(Type type) where T : Object
    {
        string[] names = Enum.GetNames(type);
        Object[] objects = new Object[names.Length];
        _objects[typeof(T)] = objects;

        for (int i = 0; i < names.Length; i++)
        {
            if (typeof(T) == typeof(GameObject))
                objects[i] = Util.FindChild(gameObject, names[i], true);
            else
                objects[i] = Util.FindChild<T>(gameObject, names[i], true);

            if (objects[i] == null)
                Debug.LogWarning($"[UI_Base] Failed to bind ({names[i]}) on {GetType().Name}");
        }
    }

    protected void BindObjects(Type type)         { Bind<GameObject>(type); }
    protected void BindImages(Type type)          { Bind<Image>(type); }
    protected void BindTexts(Type type)           { Bind<TMP_Text>(type); }
    protected void BindButtons(Type type)         { Bind<Button>(type); }
    protected void BindToggles(Type type)         { Bind<Toggle>(type); }
    protected void BindSliders(Type type)         { Bind<Slider>(type); }

    protected T Get<T>(int idx) where T : Object
    {
        if (_objects.TryGetValue(typeof(T), out var arr) == false) return null;
        return arr[idx] as T;
    }

    protected GameObject GetObject(int idx)  => Get<GameObject>(idx);
    protected TMP_Text   GetText(int idx)    => Get<TMP_Text>(idx);
    protected Button     GetButton(int idx)  => Get<Button>(idx);
    protected Image      GetImage(int idx)   => Get<Image>(idx);
    protected Toggle     GetToggle(int idx)  => Get<Toggle>(idx);
    protected Slider     GetSlider(int idx)  => Get<Slider>(idx);

    public static void BindEvent(GameObject go, Action<PointerEventData> action = null,
                                  Define.ETouchEvent type = Define.ETouchEvent.Click)
    {
        UI_EventHandler evt = Util.GetOrAddComponent<UI_EventHandler>(go);

        switch (type)
        {
            case Define.ETouchEvent.Click:        evt.OnClickHandler       -= action; evt.OnClickHandler       += action; break;
            case Define.ETouchEvent.Pressed:      evt.OnPressedHandler     -= action; evt.OnPressedHandler     += action; break;
            case Define.ETouchEvent.PointerDown:  evt.OnPointerDownHandler -= action; evt.OnPointerDownHandler += action; break;
            case Define.ETouchEvent.PointerUp:    evt.OnPointerUpHandler   -= action; evt.OnPointerUpHandler   += action; break;
            case Define.ETouchEvent.BeginDrag:    evt.OnBeginDragHandler   -= action; evt.OnBeginDragHandler   += action; break;
            case Define.ETouchEvent.Drag:         evt.OnDragHandler        -= action; evt.OnDragHandler        += action; break;
            case Define.ETouchEvent.EndDrag:      evt.OnEndDragHandler     -= action; evt.OnEndDragHandler     += action; break;
            case Define.ETouchEvent.LongPressed:  evt.OnLongPressHandler   -= action; evt.OnLongPressHandler   += action; break;
            case Define.ETouchEvent.Enter:        evt.OnEnterHandler       -= action; evt.OnEnterHandler       += action; break;
        }
    }
}
