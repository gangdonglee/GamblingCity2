using UnityEngine;
using static Define;

/// <summary>
/// 차량 컨트롤러. 내구도/충돌/폭발 처리.
/// </summary>
public class VehicleController : BaseController
{
    public OwnedVehicle OwnedData;

    public override bool Init()
    {
        if (base.Init() == false) return false;
        ObjectType = EObjectType.Vehicle;
        return true;
    }

    void OnCollisionEnter(Collision col)
    {
        if (OwnedData == null) return;

        Managers.Vehicle.OnVehicleHit(OwnedData);
        // TODO: 부딪친 위치에 스파크 이펙트

        if (OwnedData.State == EVehicleState.Destroyed)
            Invoke(nameof(Explode), VEHICLE_EXPLOSION_DELAY);
    }

    void Explode()
    {
        // TODO: 폭발 이펙트 + 사운드

        if (Managers.Player.CurrentVehicle == this)
        {
            Managers.Player.TakeDamage(Managers.Player.MaxHp);
        }
        else
        {
            float dist = Vector3.Distance(transform.position, Managers.Game.Player?.transform.position ?? transform.position);
            if (dist <= VEHICLE_EXPLOSION_RANGE)
                Managers.Player.TakeDamage(Managers.Player.MaxHp / 2);
        }

        Managers.Resource.Destroy(gameObject);
    }
}
