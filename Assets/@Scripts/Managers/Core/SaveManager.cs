using System;
using System.Collections.Generic;
using System.IO;
using UnityEngine;

/// <summary>
/// 도박도시 세이브 매니저.
/// 기획서: "집에서 잘 때만" 저장. 슬롯 기반 + 스크린샷.
/// </summary>
public class SaveManager
{
    public const int MAX_SAVE_SLOTS = 10;
    public const string SAVE_DIR = "Saves";
    public const string SAVE_EXT = ".json";

    string _saveRoot;

    public void Init()
    {
        _saveRoot = Path.Combine(Application.persistentDataPath, SAVE_DIR);
        if (Directory.Exists(_saveRoot) == false)
            Directory.CreateDirectory(_saveRoot);
    }

    public List<SaveSlotInfo> GetAllSlotInfos()
    {
        var list = new List<SaveSlotInfo>();
        for (int i = 0; i < MAX_SAVE_SLOTS; i++)
        {
            string path = GetSavePath(i);
            if (File.Exists(path) == false) continue;

            try
            {
                string json = File.ReadAllText(path);
                SaveData data = JsonUtility.FromJson<SaveData>(json);
                list.Add(new SaveSlotInfo
                {
                    SlotIndex = i,
                    SaveName = data.SaveName,
                    SavedTimeUtcTicks = data.SavedTimeUtcTicks,
                    PlayerName = data.GameData?.UserName ?? "Player",
                    Money = data.GameData?.Money ?? 0,
                    PlayerLevel = data.GameData?.PlayerLevel ?? 1,
                    ScreenshotPath = GetScreenshotPath(i),
                });
            }
            catch (Exception e)
            {
                Debug.LogWarning($"[SaveManager] Slot {i} corrupt : {e.Message}");
            }
        }
        return list;
    }

    public bool Save(int slotIndex, SaveData data, Texture2D screenshot = null)
    {
        try
        {
            data.SavedTimeUtcTicks = DateTime.UtcNow.Ticks;
            string json = JsonUtility.ToJson(data, true);
            File.WriteAllText(GetSavePath(slotIndex), json);

            if (screenshot != null)
                File.WriteAllBytes(GetScreenshotPath(slotIndex), screenshot.EncodeToPNG());

            Debug.Log($"[SaveManager] Saved slot {slotIndex}");
            return true;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Save failed : {e.Message}");
            return false;
        }
    }

    public SaveData Load(int slotIndex)
    {
        string path = GetSavePath(slotIndex);
        if (File.Exists(path) == false) return null;

        try
        {
            string json = File.ReadAllText(path);
            SaveData data = JsonUtility.FromJson<SaveData>(json);
            Managers.Event.Raise(Define.EEventType.SaveLoaded);
            return data;
        }
        catch (Exception e)
        {
            Debug.LogError($"[SaveManager] Load failed : {e.Message}");
            return null;
        }
    }

    public void Delete(int slotIndex)
    {
        string p = GetSavePath(slotIndex);
        if (File.Exists(p)) File.Delete(p);
        string s = GetScreenshotPath(slotIndex);
        if (File.Exists(s)) File.Delete(s);
    }

    string GetSavePath(int slotIndex)       => Path.Combine(_saveRoot, $"save_{slotIndex}{SAVE_EXT}");
    string GetScreenshotPath(int slotIndex) => Path.Combine(_saveRoot, $"save_{slotIndex}.png");
}

public class SaveSlotInfo
{
    public int SlotIndex;
    public string SaveName;
    public long SavedTimeUtcTicks;
    public string PlayerName;
    public long Money;
    public int PlayerLevel;
    public string ScreenshotPath;

    public DateTime SavedTimeLocal => new DateTime(SavedTimeUtcTicks, DateTimeKind.Utc).ToLocalTime();
}
