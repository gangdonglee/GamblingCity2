using System;
using System.Collections.Generic;
using UnityEngine;

// 데이터 시트(@Resources/Data/*.json) → Addressables(라벨 "Data", 키=시트탭명) → Dictionary.
// 시트 → JSON 변환은 Tools/Sheets/Import All 메뉴 (SheetImporter).
public class DataManager
{
    public Dictionary<int, ItemData>          ItemDic    { get; private set; } = new Dictionary<int, ItemData>();
    public Dictionary<int, FoodData>          FoodDic    { get; private set; } = new Dictionary<int, FoodData>();
    public Dictionary<int, GamblerData>       GamblerDic { get; private set; } = new Dictionary<int, GamblerData>();
    public Dictionary<int, MissionData>       MissionDic { get; private set; } = new Dictionary<int, MissionData>();
    public Dictionary<int, VehicleData>       VehicleDic { get; private set; } = new Dictionary<int, VehicleData>();
    public Dictionary<int, HouseData>         HouseDic   { get; private set; } = new Dictionary<int, HouseData>();
    public Dictionary<int, SkillData>         SkillDic   { get; private set; } = new Dictionary<int, SkillData>();
    public Dictionary<int, GamblingVenueData> VenueDic   { get; private set; } = new Dictionary<int, GamblingVenueData>();

    public void Init()
    {
        LoadDic("Item",    ItemDic,    x => x.ItemId);
        LoadDic("Food",    FoodDic,    x => x.FoodId);
        LoadDic("Gambler", GamblerDic, x => x.GamblerId);
        LoadDic("Mission", MissionDic, x => x.MissionId);
        LoadDic("Vehicle", VehicleDic, x => x.VehicleId);
        LoadDic("House",   HouseDic,   x => x.HouseId);
        LoadDic("Skill",   SkillDic,   x => x.SkillId);
        LoadDic("Venue",   VenueDic,   x => x.VenueId);
    }

    void LoadDic<T>(string sheetName, Dictionary<int, T> dic, Func<T, int> keySelector)
    {
        // Addressables 키 사전 확인 — 시트 미생성은 정상 상태이므로 조용히 skip.
        if (!Managers.Resource.HasAsset<TextAsset>(sheetName))
        {
            Debug.Log($"[DataManager] {sheetName} sheet not registered (skipped)");
            return;
        }

        var ta = Managers.Resource.Load<TextAsset>(sheetName);
        if (ta == null) return;

        var list = JsonHelper.FromJson<T>(ta.text);
        dic.Clear();
        foreach (var item in list)
            dic[keySelector(item)] = item;
        Debug.Log($"[DataManager] {sheetName}: {dic.Count} loaded");
    }
}
