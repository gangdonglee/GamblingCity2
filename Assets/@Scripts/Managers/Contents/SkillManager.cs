using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 타짜 스킬 트리(설계자/관전자/마술사) 상태 / 사용 / 들킬 확률 계산.
/// </summary>
public class SkillManager
{
    public Dictionary<ETazzaSkill, int> SkillLevels { get; private set; } = new Dictionary<ETazzaSkill, int>
    {
        { ETazzaSkill.Designer, 0 },
        { ETazzaSkill.Observer, 0 },
        { ETazzaSkill.Magician, 0 },
    };

    public Dictionary<ETazzaSkill, int> RemainingUses { get; private set; } = new Dictionary<ETazzaSkill, int>();

    public void Init() { }

    public bool TryLearnSkill(ETazzaSkill skill)
    {
        var data = Managers.Game.Data;
        if (data.SkillPoints <= 0) return false;
        if (SkillLevels[skill] >= 5) return false;

        data.SkillPoints--;
        SkillLevels[skill]++;
        Managers.Event.Raise(EEventType.SkillPointChanged);
        return true;
    }

    /// <summary>들킬 기본 확률 + 아이템/음식 보정.</summary>
    public float GetDetectChance(ETazzaSkill skill)
    {
        float baseChance;
        switch (skill)
        {
            case ETazzaSkill.Designer: baseChance = SKILL_DETECT_DESIGNER; break;
            case ETazzaSkill.Observer: baseChance = SKILL_DETECT_OBSERVER; break;
            case ETazzaSkill.Magician: baseChance = SKILL_DETECT_MAGICIAN; break;
            default: return 0f;
        }

        float multiplier = 1f;

        // 음식 버프
        switch (Managers.Game.Data.ActiveFoodBuff)
        {
            case EFoodType.HotDog:    multiplier /= 1.2f; break;
            case EFoodType.Hamburger: multiplier /= 1.3f; break;
        }

        // 장착 아이템 보정
        int eq = Managers.Inventory.EquippedItemId;
        if (eq == ITEM_ID_ATTENTION_DOLL) multiplier *= 0.9f; // 들킬 확률 -10%
        if (eq == ITEM_ID_LONELY_RING)    multiplier  = 0f;   // 들킬 확률 0% (사용 횟수 5)

        return Mathf.Clamp01(baseChance * multiplier);
    }

    /// <summary>스킬 발동 → 들킴 판정. true면 의심도 +1.</summary>
    public bool RollDetect(ETazzaSkill skill)
    {
        float chance = GetDetectChance(skill);
        bool detected = Random.value < chance;
        if (detected)
            Managers.Game.Suspicion++;
        return detected;
    }
}
