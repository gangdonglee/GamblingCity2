using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 마트 아이템(반지/장갑/라이터 등) 인벤토리.
/// 기획서: 한번에 하나씩만 착용 가능, NPC는 착용 불가.
/// </summary>
public class InventoryManager
{
    public List<int> OwnedItemIds { get; private set; } = new List<int>();
    public int EquippedItemId { get; private set; } = 0;
    public Dictionary<int, int> ItemUsesLeft { get; private set; } = new Dictionary<int, int>(); // 사용 횟수 제한 아이템

    public void AddItem(int itemId)
    {
        if (Managers.Data.ItemDic.TryGetValue(itemId, out var data) == false) return;

        OwnedItemIds.Add(itemId);
        if (data.MaxUses > 0)
            ItemUsesLeft[itemId] = data.MaxUses;

        Managers.Event.Raise(EEventType.InventoryChanged);
    }

    public bool Equip(int itemId)
    {
        if (OwnedItemIds.Contains(itemId) == false) return false;
        EquippedItemId = itemId;
        Managers.Event.Raise(EEventType.InventoryChanged);
        return true;
    }

    public void Unequip()
    {
        EquippedItemId = 0;
        Managers.Event.Raise(EEventType.InventoryChanged);
    }

    /// <summary>아이템 1회 사용 처리. 횟수 0이 되면 자동 해제.</summary>
    public bool ConsumeUse(int itemId)
    {
        if (ItemUsesLeft.TryGetValue(itemId, out int left) == false) return true;
        if (left <= 0) return false;

        ItemUsesLeft[itemId] = left - 1;
        if (ItemUsesLeft[itemId] <= 0 && EquippedItemId == itemId)
            Unequip();
        return true;
    }
}
