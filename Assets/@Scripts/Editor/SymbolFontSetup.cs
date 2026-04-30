#if UNITY_EDITOR
using System.Collections.Generic;
using TMPro;
using UnityEditor;
using UnityEngine;
using UnityEngine.TextCore.LowLevel;

// LiberationSans SDF가 못 그리는 ♠♥◆♣ 같은 BMP 기호 글리프를 Segoe UI Symbol fallback으로 채움.
// Tools > Gambling > Setup Symbol Font 한 번 실행하면 영구 등록.
public static class SymbolFontSetup
{
    const string TTF_PATH = "Assets/Fonts/seguisym.ttf";
    const string SDF_PATH = "Assets/Fonts/SegoeUISymbol_SDF.asset";

    [MenuItem("Tools/Gambling/Setup Symbol Font", priority = 201)]
    public static void Setup()
    {
        Font ttf = AssetDatabase.LoadAssetAtPath<Font>(TTF_PATH);
        if (ttf == null)
        {
            Debug.LogError($"[SymbolFont] {TTF_PATH} not found. Run PowerShell font copy first.");
            return;
        }

        TMP_FontAsset defaultFont = TMP_Settings.defaultFontAsset;
        if (defaultFont == null)
        {
            Debug.LogError("[SymbolFont] TMP defaultFontAsset is null. Window > TextMeshPro > Import TMP Essential Resources 후 다시 실행.");
            return;
        }

        // 기존 stale SDF 제거 (이전 실행에서 atlas/material이 sub-asset으로 저장 안 됐을 수 있음).
        // fallback 테이블에서도 빠진 reference 정리.
        var existing = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SDF_PATH);
        if (existing != null)
        {
            if (defaultFont.fallbackFontAssetTable != null)
                defaultFont.fallbackFontAssetTable.Remove(existing);
            AssetDatabase.DeleteAsset(SDF_PATH);
            Debug.Log("[SymbolFont] Removed stale SDF asset");
        }

        // Dynamic SDF 신규 생성
        var symbolFont = TMP_FontAsset.CreateFontAsset(
            ttf,
            samplingPointSize: 90,
            atlasPadding: 9,
            renderMode: GlyphRenderMode.SDFAA,
            atlasWidth: 1024,
            atlasHeight: 1024,
            atlasPopulationMode: AtlasPopulationMode.Dynamic,
            enableMultiAtlasSupport: true);
        AssetDatabase.CreateAsset(symbolFont, SDF_PATH);

        // Material + Atlas Texture를 같은 .asset의 sub-asset으로 등록
        // (안 하면 GC되어 MissingReferenceException 발생)
        if (symbolFont.material != null && AssetDatabase.GetAssetPath(symbolFont.material) != SDF_PATH)
            AssetDatabase.AddObjectToAsset(symbolFont.material, symbolFont);

        if (symbolFont.atlasTextures != null)
        {
            foreach (var tex in symbolFont.atlasTextures)
            {
                if (tex == null) continue;
                if (AssetDatabase.GetAssetPath(tex) == SDF_PATH) continue;
                AssetDatabase.AddObjectToAsset(tex, symbolFont);
            }
        }

        EditorUtility.SetDirty(symbolFont);
        AssetDatabase.SaveAssets();
        AssetDatabase.ImportAsset(SDF_PATH, ImportAssetOptions.ForceUpdate);

        // 다시 로드 (sub-asset 등록 후 reference refresh)
        symbolFont = AssetDatabase.LoadAssetAtPath<TMP_FontAsset>(SDF_PATH);

        // Fallback 등록
        if (defaultFont.fallbackFontAssetTable == null)
            defaultFont.fallbackFontAssetTable = new List<TMP_FontAsset>();

        if (!defaultFont.fallbackFontAssetTable.Contains(symbolFont))
        {
            defaultFont.fallbackFontAssetTable.Add(symbolFont);
            EditorUtility.SetDirty(defaultFont);
            Debug.Log($"[SymbolFont] Added to '{defaultFont.name}' fallback table");
        }

        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log($"[SymbolFont] Done. {SDF_PATH} 재생성 + sub-asset 등록 완료. Play 재시작 후 ♠♥◆♣ 표시 확인.");
    }
}
#endif
