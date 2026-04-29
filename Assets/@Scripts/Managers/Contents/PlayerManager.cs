using static Define;

/// <summary>
/// 플레이어 캐릭터 전용 상태(체력 / 위치 / 현재 차량 / 현재 위치한 건물 등).
/// GameData(영구) 와는 별개로 현재 세션 상태 관리.
/// </summary>
public class PlayerManager
{
    public int Hp { get; set; } = DEFAULT_PLAYER_HP;
    public int MaxHp { get; private set; } = DEFAULT_PLAYER_HP;

    public PlayerController Controller { get; set; }
    public VehicleController CurrentVehicle { get; set; }
    public EVenueType CurrentVenue { get; set; } = EVenueType.None;
    public EZoneType CurrentZone { get; set; } = EZoneType.None;

    public bool IsDriving => CurrentVehicle != null;

    public void TakeDamage(int dmg)
    {
        Hp = UnityEngine.Mathf.Clamp(Hp - dmg, 0, MaxHp);
        if (Hp <= 0) OnDie();
    }

    public void Heal(int amount)
    {
        Hp = UnityEngine.Mathf.Clamp(Hp + amount, 0, MaxHp);
    }

    void OnDie()
    {
        // 기획서: 사망 시 꿈이었다는 설정으로 마지막 저장 불러오기
        UnityEngine.Debug.Log("[PlayerManager] Player died - reload last save");
        // TODO: SaveManager.LastSlot 으로 자동 로드
    }
}
