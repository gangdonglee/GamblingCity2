using System;
using System.Collections.Generic;
using static Define;

/// <summary>
/// 약결합 이벤트 버스. UI/매니저 간 통신용.
/// 사용: Managers.Event.AddEvent(EEventType.MoneyChanged, OnMoney);
/// </summary>
public class EventManager
{
    Dictionary<EEventType, Action> _events = new Dictionary<EEventType, Action>();
    Dictionary<EEventType, Action<object>> _eventsWithArg = new Dictionary<EEventType, Action<object>>();

    public void AddEvent(EEventType type, Action action)
    {
        if (_events.ContainsKey(type) == false) _events[type] = null;
        _events[type] -= action;
        _events[type] += action;
    }

    public void RemoveEvent(EEventType type, Action action)
    {
        if (_events.ContainsKey(type) == false) return;
        _events[type] -= action;
    }

    public void Raise(EEventType type)
    {
        if (_events.TryGetValue(type, out var act)) act?.Invoke();
    }

    public void AddEvent(EEventType type, Action<object> action)
    {
        if (_eventsWithArg.ContainsKey(type) == false) _eventsWithArg[type] = null;
        _eventsWithArg[type] -= action;
        _eventsWithArg[type] += action;
    }

    public void RemoveEvent(EEventType type, Action<object> action)
    {
        if (_eventsWithArg.ContainsKey(type) == false) return;
        _eventsWithArg[type] -= action;
    }

    public void Raise(EEventType type, object arg)
    {
        if (_eventsWithArg.TryGetValue(type, out var act)) act?.Invoke(arg);
    }

    public void Clear()
    {
        _events.Clear();
        _eventsWithArg.Clear();
    }
}
