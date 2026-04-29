using System;
using System.Collections;
using UnityEngine;
using UnityEngine.EventSystems;

public class UI_EventHandler : MonoBehaviour,
    IPointerClickHandler, IPointerDownHandler, IPointerUpHandler,
    IBeginDragHandler, IDragHandler, IEndDragHandler, IPointerEnterHandler
{
    public event Action<PointerEventData> OnClickHandler;
    public event Action<PointerEventData> OnPressedHandler;
    public event Action<PointerEventData> OnPointerDownHandler;
    public event Action<PointerEventData> OnPointerUpHandler;
    public event Action<PointerEventData> OnBeginDragHandler;
    public event Action<PointerEventData> OnDragHandler;
    public event Action<PointerEventData> OnEndDragHandler;
    public event Action<PointerEventData> OnLongPressHandler;
    public event Action<PointerEventData> OnEnterHandler;

    const float LONG_PRESS_THRESHOLD = 0.6f;

    Coroutine _pressedRoutine;
    Coroutine _longPressRoutine;

    public void OnPointerClick(PointerEventData eventData)
    {
        OnClickHandler?.Invoke(eventData);
    }

    public void OnPointerDown(PointerEventData eventData)
    {
        OnPointerDownHandler?.Invoke(eventData);

        if (OnPressedHandler != null)
            _pressedRoutine = StartCoroutine(CoPressed(eventData));

        if (OnLongPressHandler != null)
            _longPressRoutine = StartCoroutine(CoLongPress(eventData));
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        OnPointerUpHandler?.Invoke(eventData);
        StopRoutine(ref _pressedRoutine);
        StopRoutine(ref _longPressRoutine);
    }

    public void OnBeginDrag(PointerEventData eventData) => OnBeginDragHandler?.Invoke(eventData);
    public void OnDrag(PointerEventData eventData)      => OnDragHandler?.Invoke(eventData);
    public void OnEndDrag(PointerEventData eventData)   => OnEndDragHandler?.Invoke(eventData);
    public void OnPointerEnter(PointerEventData eventData) => OnEnterHandler?.Invoke(eventData);

    IEnumerator CoPressed(PointerEventData eventData)
    {
        while (true)
        {
            OnPressedHandler?.Invoke(eventData);
            yield return null;
        }
    }

    IEnumerator CoLongPress(PointerEventData eventData)
    {
        yield return new WaitForSeconds(LONG_PRESS_THRESHOLD);
        OnLongPressHandler?.Invoke(eventData);
    }

    void StopRoutine(ref Coroutine co)
    {
        if (co != null) StopCoroutine(co);
        co = null;
    }
}
