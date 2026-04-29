// EXCELDATAREADER 정의를 활성화하려면:
// Project Settings > Player > Other Settings > Scripting Define Symbols 에 EXCELDATAREADER 추가
// (DLL 4개를 Assets/Plugins/ 에 넣은 후)
#if UNITY_EDITOR && EXCELDATAREADER
using System;
using System.Collections.Generic;
using System.Data;
using System.IO;
using System.Reflection;
using System.Text;
using ExcelDataReader;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;

// 기획서 시트(Design.xlsx) → JSON + Addressables 등록.
// 시트 탭 이름 = JSON 파일명 = Addressables 키.
// 시트 첫 row = 컬럼명 (DTO 필드명과 일치).
public static class SheetImporter
{
    const string SHEET_PATH        = "Sheets/Design.xlsx"; // 프로젝트 루트 기준
    const string OUTPUT_DIR        = "Assets/@Resources/Data";
    const string ADDRESSABLES_GROUP = "Data";

    [MenuItem("Tools/Sheets/Import All", priority = 100)]
    public static void ImportAll()
    {
        string projectRoot = Path.GetFullPath(Path.Combine(Application.dataPath, ".."));
        string xlsxPath = Path.Combine(projectRoot, SHEET_PATH);

        if (!File.Exists(xlsxPath))
        {
            Debug.LogError($"[SheetImporter] {SHEET_PATH} not found at {xlsxPath}");
            return;
        }

        // .xlsx (OOXML)만 사용. .xls/비-Unicode 쓰려면 System.Text.Encoding.CodePages 필요하지만
        // 그 DLL이 System.Runtime.CompilerServices.Unsafe 의존성으로 Unity Mono와 충돌 → .xlsx만 쓰는 게 깔끔.

        Directory.CreateDirectory(Path.Combine(projectRoot, OUTPUT_DIR));

        DataSet ds;
        using (var stream = File.Open(xlsxPath, FileMode.Open, FileAccess.Read))
        using (var reader = ExcelReaderFactory.CreateReader(stream))
        {
            ds = reader.AsDataSet(new ExcelDataSetConfiguration
            {
                ConfigureDataTable = _ => new ExcelDataTableConfiguration { UseHeaderRow = true }
            });
        }

        var imported = new List<string>();
        imported.Add(ImportSheet<ItemData>(ds, "Item"));
        imported.Add(ImportSheet<FoodData>(ds, "Food"));
        imported.Add(ImportSheet<GamblerData>(ds, "Gambler"));
        imported.Add(ImportSheet<MissionData>(ds, "Mission"));
        imported.Add(ImportSheet<VehicleData>(ds, "Vehicle"));
        imported.Add(ImportSheet<HouseData>(ds, "House"));
        imported.Add(ImportSheet<SkillData>(ds, "Skill"));
        imported.Add(ImportSheet<GamblingVenueData>(ds, "Venue"));

        AssetDatabase.Refresh();

        // Addressables 등록 (Refresh로 .json이 import된 뒤에 GUID 발급되므로 Refresh 후 수행)
        foreach (var sheetName in imported)
        {
            if (!string.IsNullOrEmpty(sheetName))
                RegisterAddressable(sheetName);
        }

        AssetDatabase.SaveAssets();
        Debug.Log("[SheetImporter] Done.");
    }

    static string ImportSheet<T>(DataSet ds, string tabName) where T : new()
    {
        if (!ds.Tables.Contains(tabName))
        {
            Debug.LogWarning($"[SheetImporter] tab '{tabName}' not found, skipped");
            return null;
        }

        DataTable table = ds.Tables[tabName];
        var fields = typeof(T).GetFields(BindingFlags.Public | BindingFlags.Instance);
        var list = new List<T>();

        foreach (DataRow row in table.Rows)
        {
            // 첫 컬럼이 비어 있으면 빈 row로 간주하고 skip
            if (row.IsNull(0)) continue;

            var obj = new T();
            foreach (var field in fields)
            {
                if (!table.Columns.Contains(field.Name)) continue;

                object cell = row[field.Name];
                if (cell == DBNull.Value || cell == null) continue;

                try
                {
                    object val = ConvertCell(cell, field.FieldType);
                    field.SetValue(obj, val);
                }
                catch (Exception e)
                {
                    Debug.LogError($"[SheetImporter] {tabName}.{field.Name} = '{cell}' parse failed: {e.Message}");
                }
            }
            list.Add(obj);
        }

        string json = JsonHelper.ToJson(list);
        string outPath = Path.Combine(OUTPUT_DIR, $"{tabName}.json");
        File.WriteAllText(outPath, json, new UTF8Encoding(false));
        Debug.Log($"[SheetImporter] {tabName}: {list.Count} rows → {outPath}");
        return tabName;
    }

    static object ConvertCell(object cell, Type targetType)
    {
        string s = cell.ToString().Trim();

        if (targetType.IsEnum)
            return Enum.Parse(targetType, s, ignoreCase: true);
        if (targetType == typeof(int))
            return Convert.ToInt32(double.Parse(s));
        if (targetType == typeof(long))
            return Convert.ToInt64(double.Parse(s));
        if (targetType == typeof(float))
            return float.Parse(s);
        if (targetType == typeof(double))
            return double.Parse(s);
        if (targetType == typeof(bool))
            return bool.Parse(s);
        if (targetType == typeof(string))
            return s;

        return Convert.ChangeType(cell, targetType);
    }

    static void RegisterAddressable(string sheetName)
    {
        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogWarning("[SheetImporter] AddressableAssetSettings not found");
            return;
        }

        var group = settings.FindGroup(ADDRESSABLES_GROUP);
        if (group == null)
        {
            group = settings.CreateGroup(
                ADDRESSABLES_GROUP,
                setAsDefaultGroup: false,
                readOnly: false,
                postEvent: false,
                schemasToCopy: null,
                typeof(BundledAssetGroupSchema),
                typeof(ContentUpdateGroupSchema));
            Debug.Log($"[SheetImporter] Created Addressables group '{ADDRESSABLES_GROUP}'");
        }

        string assetPath = $"{OUTPUT_DIR}/{sheetName}.json";
        string guid = AssetDatabase.AssetPathToGUID(assetPath);
        if (string.IsNullOrEmpty(guid))
        {
            Debug.LogWarning($"[SheetImporter] {assetPath} not yet imported, skip Addressables");
            return;
        }

        var entry = settings.CreateOrMoveEntry(guid, group, readOnly: false, postEvent: false);
        entry.address = sheetName; // 키 = 시트 탭 이름
    }
}
#endif
