using System;
using System.Collections.Generic;
using static Define;

/// <summary>
/// 도박도시 영구 데이터. JSON 직렬화 가능한 형태로 GameManager 에 보관.
/// </summary>
[Serializable]
public class GameData
{
    public string UserName = "Player";
    public int    PlayerLevel = 1;
    public int    Exp = 0;
    public int    SkillPoints = 0;
    public int    Fame = 0;
    public int    Suspicion = 0;
    public int    Evaluation = 0;       // 서브 미션 평가도
    public long   Money = 0;
    public bool   IsMainStoryProgressing = false;

    // 집/차고
    public EHouseGrade HouseGrade = EHouseGrade.None;
    public long HouseSafeMoney = 0;     // 집 금고 - 몰수되지 않음

    // 음식 버프
    public EFoodType ActiveFoodBuff = EFoodType.None;

    // 인벤토리
    public List<int> OwnedItemIds = new List<int>();
    public int EquippedItemId = 0;

    // 차량 (소유/렌트)
    public List<OwnedVehicle> OwnedVehicles = new List<OwnedVehicle>();

    // 도박꾼 친밀도
    public List<GamblerRuntime> Gamblers = new List<GamblerRuntime>();

    // 진행도 / 플래그
    public List<int> ClearedMainMissions = new List<int>();
    public List<int> UnlockedZones = new List<int> { (int)EZoneType.Call };

    // 세이브 시점 위치 (집에서만 저장)
    public float LastSavePosX, LastSavePosY, LastSavePosZ;
    public string LastSaveScene = "GameScene";
}

[Serializable]
public class SaveData
{
    public string SaveName = "AutoSave";
    public long   SavedTimeUtcTicks;
    public GameData GameData = new GameData();
}
