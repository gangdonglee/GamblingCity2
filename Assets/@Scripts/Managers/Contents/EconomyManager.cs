using UnityEngine;
using static Define;

/// <summary>
/// 도박도시 경제 룰 게이트웨이: 구역별 보유 한도, 경찰 매수, 차량/집 구입 등
/// 자금 관련 비즈니스 룰을 한 곳에 모음. (실제 차감/지급은 GameManager 호출)
/// </summary>
public class EconomyManager
{
    public void Init() { }

    public int GetZoneMoneyCap(EZoneType zone)
    {
        switch (zone)
        {
            case EZoneType.Call: return ZONE_LIMIT_CALL;
            case EZoneType.Half: return ZONE_LIMIT_HALF;
            case EZoneType.AllIn: return int.MaxValue;
        }
        return int.MaxValue;
    }

    /// <summary>
    /// 경찰 매수 비용. 구역별 차등.
    /// </summary>
    public int GetPoliceBribeCost(EZoneType zone)
    {
        switch (zone)
        {
            case EZoneType.Call: return 1_000;
            case EZoneType.Half: return 10_000;
        }
        return 0;
    }

    /// <summary>
    /// 경찰 출몰 시 보유 자금이 한도 초과면 매수 금액의 2배가 벌금.
    /// </summary>
    public bool TryPayPoliceFine(EZoneType zone)
    {
        long money = Managers.Game.Money;
        int cap = GetZoneMoneyCap(zone);
        if (money <= cap) return true;

        int fine = GetPoliceBribeCost(zone) * 2;
        if (Managers.Game.TrySpendMoney(fine) == false)
        {
            Debug.Log("[Economy] Cannot pay police fine - insufficient");
            return false;
        }
        return true;
    }

    /// <summary>
    /// 차량 구매. 차고에 빈 자리가 있어야 한다.
    /// </summary>
    public bool TryBuyVehicle(int vehicleId)
    {
        if (Managers.Data.VehicleDic.TryGetValue(vehicleId, out var vd) == false) return false;

        if (Managers.Vehicle.HasGarageSpace() == false) return false;
        if (Managers.Game.TrySpendMoney(vd.Price) == false) return false;

        Managers.Vehicle.AddOwnedVehicle(vehicleId);
        return true;
    }

    public bool TryRentVehicle(int vehicleId)
    {
        if (Managers.Data.VehicleDic.TryGetValue(vehicleId, out var vd) == false) return false;
        // 빌릴 수 있는 차량은 1번에 1개씩 (중첩 불가)
        if (Managers.Vehicle.IsRenting()) return false;

        int rentPrice = Mathf.Max(1, vd.Price / 10);
        if (Managers.Game.TrySpendMoney(rentPrice) == false) return false;

        Managers.Vehicle.AddRentedVehicle(vehicleId);
        return true;
    }
}
