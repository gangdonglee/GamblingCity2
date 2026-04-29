using UnityEngine;
using static Define;

/// <summary>
/// 3D 오픈월드 플레이어 컨트롤러. 이동/뛰기/상호작용/차량 탑승.
/// </summary>
public class PlayerController : CreatureController
{
    public Transform CameraPivot;

    Vector2 _moveAxis;
    bool _isSprinting;

    public override bool Init()
    {
        if (base.Init() == false) return false;

        ObjectType = EObjectType.Player;
        Managers.Game.Player = this;
        Managers.Player.Controller = this;

        Managers.Input.OnMoveAxis += axis => _moveAxis = axis;
        Managers.Input.OnAction += OnInputAction;
        return true;
    }

    void Update()
    {
        if (Managers.Player.IsDriving) return;
        Move();
    }

    void Move()
    {
        float speed = _isSprinting ? _sprintSpeed : _moveSpeed;
        Vector3 forward = CameraPivot ? CameraPivot.forward : transform.forward;
        Vector3 right   = CameraPivot ? CameraPivot.right   : transform.right;
        forward.y = right.y = 0;
        forward.Normalize(); right.Normalize();

        Vector3 move = (forward * _moveAxis.y + right * _moveAxis.x) * speed;
        if (_charCtrl != null)
            _charCtrl.Move(move * Time.deltaTime);
        else
            transform.position += move * Time.deltaTime;
    }

    void OnInputAction(EPlayerInputAction action)
    {
        switch (action)
        {
            case EPlayerInputAction.Sprint:           _isSprinting = !_isSprinting; break;
            case EPlayerInputAction.Interact:         TryInteract(); break;
            case EPlayerInputAction.VehicleEnterExit: ToggleVehicle(); break;
        }
    }

    void TryInteract() { /* 기획서: E - 상호작용 */ }
    void ToggleVehicle() { /* 기획서: F - 차량 탑승/하차 */ }

    protected override void OnDie()
    {
        Managers.Player.TakeDamage(MaxHp);
    }
}
