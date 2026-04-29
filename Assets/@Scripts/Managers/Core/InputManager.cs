using System;
using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 기획서 PC 조작키 매핑. 키 → EPlayerInputAction 변환 후 액션 이벤트 발행.
/// </summary>
public class InputManager
{
    public event Action<EPlayerInputAction> OnAction;
    public event Action<Vector2>            OnMoveAxis;
    public event Action<Vector2>            OnLook;

    Dictionary<KeyCode, EPlayerInputAction> _bindings = new Dictionary<KeyCode, EPlayerInputAction>();

    public bool InputEnabled { get; set; } = true;
    public bool IsGamblingMode { get; set; }    // 도박 중에는 베팅 단축키만 받음

    public void Init()
    {
        // 기획서: WASD 이동, Shift 뛰기, E 상호작용, F 차량, ESC 메뉴, M/K/TAB/T 등
        _bindings[KeyCode.LeftShift] = EPlayerInputAction.Sprint;
        _bindings[KeyCode.E]         = EPlayerInputAction.Interact;
        _bindings[KeyCode.F]         = EPlayerInputAction.VehicleEnterExit;
        _bindings[KeyCode.Alpha1]    = EPlayerInputAction.BetCall;
        _bindings[KeyCode.Alpha2]    = EPlayerInputAction.BetHalf;
        _bindings[KeyCode.Alpha3]    = EPlayerInputAction.BetDie;
        _bindings[KeyCode.Alpha4]    = EPlayerInputAction.BetAllIn;
        _bindings[KeyCode.Tab]       = EPlayerInputAction.OpenSkillTab;
        _bindings[KeyCode.T]         = EPlayerInputAction.OpenPager;
        _bindings[KeyCode.M]         = EPlayerInputAction.OpenMap;
        _bindings[KeyCode.K]         = EPlayerInputAction.OpenSkillPage;
        _bindings[KeyCode.Escape]    = EPlayerInputAction.OpenMenu;
    }

    public void Update()
    {
        if (InputEnabled == false) return;

        // 키바인딩 폴링
        foreach (var pair in _bindings)
        {
            if (Input.GetKeyDown(pair.Key))
            {
                if (IsBettingShortcut(pair.Value) == false || IsGamblingMode)
                    OnAction?.Invoke(pair.Value);
            }
        }

        // 이동축 (도박 중엔 패 보기로 사용)
        Vector2 axis = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (axis.sqrMagnitude > 0.001f)
            OnMoveAxis?.Invoke(axis);

        Vector2 mouse = new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y"));
        if (mouse.sqrMagnitude > 0.001f)
            OnLook?.Invoke(mouse);
    }

    static bool IsBettingShortcut(EPlayerInputAction a)
    {
        return a == EPlayerInputAction.BetCall ||
               a == EPlayerInputAction.BetHalf ||
               a == EPlayerInputAction.BetDie  ||
               a == EPlayerInputAction.BetAllIn;
    }
}
