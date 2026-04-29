using System.Collections.Generic;
using static Define;

/// <summary>
/// 차고/렌트/내구도/금고 차량 데이터. 실제 월드 컨트롤러 생성은 ObjectManager 역할.
/// </summary>
public class VehicleManager
{
    /// <summary>차고에 등록된 차량 (집 등급에 따라 차고 슬롯 한정).</summary>
    public List<OwnedVehicle> Owned { get; private set; } = new List<OwnedVehicle>();
    public OwnedVehicle Rented { get; private set; }   // 동시에 1대만 가능

    public int GarageMaxSlots
    {
        get
        {
            switch (Managers.Game.Data.HouseGrade)
            {
                case EHouseGrade.Poor: return 1;
                case EHouseGrade.Mid:  return 3;
                case EHouseGrade.Rich: return 5;
            }
            return 0;
        }
    }

    public bool HasGarageSpace() => Owned.Count < GarageMaxSlots;
    public bool IsRenting() => Rented != null;

    public void AddOwnedVehicle(int vehicleId)
    {
        Owned.Add(new OwnedVehicle { VehicleId = vehicleId, Durability = DEFAULT_VEHICLE_DURABILITY, State = EVehicleState.Owned });
    }

    public void AddRentedVehicle(int vehicleId)
    {
        Rented = new OwnedVehicle { VehicleId = vehicleId, Durability = DEFAULT_VEHICLE_DURABILITY, State = EVehicleState.Rented };
    }

    public void OnVehicleHit(OwnedVehicle ov)
    {
        ov.Durability -= VEHICLE_HIT_DAMAGE;
        if (ov.Durability <= 0)
        {
            ov.State = EVehicleState.Destroyed;
            Managers.Event.Raise(EEventType.VehicleDestroyed, ov);
        }
    }

    /// <summary>차량 폭파 후 차량 가격의 1/10로 차고 복원.</summary>
    public bool TryRepair(OwnedVehicle ov)
    {
        if (ov.State != EVehicleState.Destroyed) return false;
        if (Managers.Data.VehicleDic.TryGetValue(ov.VehicleId, out var vd) == false) return false;

        int cost = System.Math.Max(1, vd.Price / 10);
        if (Managers.Game.TrySpendMoney(cost) == false) return false;

        ov.Durability = DEFAULT_VEHICLE_DURABILITY;
        ov.State = EVehicleState.Owned;
        return true;
    }
}

[System.Serializable]
public class OwnedVehicle
{
    public int VehicleId;
    public int Durability;
    public Define.EVehicleState State;
    public long SafeMoney; // 차량 안 금고 (몰수되지 않음)
}
