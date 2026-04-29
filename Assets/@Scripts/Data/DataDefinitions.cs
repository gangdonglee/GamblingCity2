using System;
using System.Collections.Generic;
using static Define;

/// <summary>
/// 데이터 시트 → 런타임 DTO. 추후 ScriptableObject 또는 JSON 시트로 채움.
/// </summary>

[Serializable]
public class ItemData
{
    public int    ItemId;
    public string Name;
    public string IconKey;
    public EItemType Type;
    public int    Price;
    public int    MaxUses;          // 0 = 무제한
    public string EffectDescription;
}

[Serializable]
public class FoodData
{
    public int    FoodId;
    public string Name;
    public EFoodType Type;
    public int    Price;
    public string EffectDescription;
}

[Serializable]
public class GamblerData
{
    public int    GamblerId;
    public string Name;
    public string PortraitKey;
    public EGamblerPersonality Personality;
    public int    Level;
    public int    SkillPoints;
}

[Serializable]
public class MissionData
{
    public int    MissionId;
    public EMissionType Type;
    public string SenderName;
    public string ContentText;
    public int    RequiredEvaluation;
    public long   RewardMin;
    public long   RewardMax;
    public float  ProfitMinRate;
    public float  ProfitMaxRate;
    public EVenueType TargetVenue;
}

[Serializable]
public class VehicleData
{
    public int    VehicleId;
    public string Name;
    public string ModelKey;
    public int    Price;
    public int    Durability;
}

[Serializable]
public class HouseData
{
    public int    HouseId;
    public string Name;
    public EHouseGrade Grade;
    public int    Price;
    public int    GarageMaxSlots;
    public long   SafeMaxMoney;
    public EZoneType Zone;
}

[Serializable]
public class SkillData
{
    public int    SkillId;
    public ETazzaSkill Skill;
    public int    Level;
    public string Name;
    public string Description;
    public float  DetectChance;
    public int    MaxUses;
    public int    DurationTurn;
    public int    CooldownTurn;
}

[Serializable]
public class GamblingVenueData
{
    public int    VenueId;
    public string Name;
    public EVenueType VenueType;
    public EGamblingDifficulty Difficulty;
    public EZoneType Zone;
    public int    MinEntryMoney;
}
