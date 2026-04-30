#if UNITY_EDITOR
using System.IO;
using TMPro;
using UnityEditor;
using UnityEditor.AddressableAssets;
using UnityEditor.AddressableAssets.Settings.GroupSchemas;
using UnityEngine;
using UnityEngine.UI;

// 도박 시각화 프리팹 자동 생성. Tools 메뉴 1클릭으로 UI_CardItem + UI_GamblingPopup 프리팹을
// 코드로 빌드 + Addressables UI 그룹에 등록.
//
// Phase 1-2 모킹용 디자인 (Phase 7에서 정식 그래픽 교체).
public static class GamblingPrefabBuilder
{
    const string ADDRESSABLES_GROUP = "UI";
    const string CARD_PREFAB_PATH   = "Assets/@Resources/UI/SubItem/UI_CardItem.prefab";
    const string POPUP_PREFAB_PATH  = "Assets/@Resources/UI/Popup/UI_GamblingPopup.prefab";

    [MenuItem("Tools/Gambling/Build UI Prefabs", priority = 200)]
    public static void BuildAll()
    {
        BuildCardItemPrefab();
        BuildGamblingPopupPrefab();
        AssetDatabase.SaveAssets();
        Debug.Log("[GamblingPrefabBuilder] Done.");
    }

    // --- UI_CardItem (80x120, 카드 1장) ---

    static void BuildCardItemPrefab()
    {
        var root = NewUI("UI_CardItem");
        SetSize(root, 80, 120);
        root.AddComponent<UI_CardItem>();

        var front = NewImage("FrontPanel", root.transform, Color.white);
        Stretch(front);

        var label = NewText("CardLabel", front.transform, string.Empty, 32, TextAlignmentOptions.Center, Color.black);
        Stretch(label.gameObject);

        var back = NewImage("BackPanel", root.transform, new Color(0.2f, 0.3f, 0.6f));
        Stretch(back);
        back.SetActive(false);

        SaveAsPrefab(root, CARD_PREFAB_PATH, "UI_CardItem");
        Object.DestroyImmediate(root);
    }

    // --- UI_GamblingPopup (1920x1080 fullscreen) ---

    static void BuildGamblingPopupPrefab()
    {
        var root = NewUI("UI_GamblingPopup");
        SetSize(root, 1920, 1080);
        var canvas = root.AddComponent<Canvas>();
        canvas.renderMode = RenderMode.ScreenSpaceOverlay;
        canvas.overrideSorting = true;
        canvas.sortingOrder = 100; // TitleScene UI 위로
        var scaler = root.AddComponent<CanvasScaler>();
        scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
        scaler.referenceResolution = new Vector2(1920, 1080);
        scaler.matchWidthOrHeight = 0.5f;
        root.AddComponent<GraphicRaycaster>();
        root.AddComponent<UI_GamblingPopup>();

        // 배경 패널
        var content = NewImage("ContentObject", root.transform, new Color(0.08f, 0.12f, 0.08f, 0.95f));
        Stretch(content);

        // === 상단: 의심도 점등 + 판돈 + 족보 + 나가기 ===
        var topRow = NewUI("TopRow", content.transform);
        SetAnchors(topRow, new Vector2(0, 1), new Vector2(1, 1), new Vector2(0.5f, 1));
        var topRT = topRow.GetComponent<RectTransform>();
        topRT.sizeDelta = new Vector2(-40, 80);
        topRT.anchoredPosition = new Vector2(0, -50);
        var topLayout = topRow.AddComponent<HorizontalLayoutGroup>();
        topLayout.padding = new RectOffset(20, 20, 10, 10);
        topLayout.spacing = 15;
        topLayout.childAlignment = TextAnchor.MiddleLeft;
        topLayout.childForceExpandWidth = false;
        topLayout.childForceExpandHeight = false;
        topLayout.childControlWidth = true;
        topLayout.childControlHeight = true;

        AddDot(topRow.transform, "SuspicionDot1");
        AddDot(topRow.transform, "SuspicionDot2");
        AddDot(topRow.transform, "SuspicionDot3");

        var potText = NewText("PotText", topRow.transform, "POT: $0", 26, TextAlignmentOptions.MidlineLeft, Color.white);
        SetPreferredSize(potText.gameObject, 280, 50);

        var rankText = NewText("HandRankText", topRow.transform, "HAND: -", 26, TextAlignmentOptions.MidlineLeft, new Color(1f, 0.85f, 0.4f));
        SetPreferredSize(rankText.gameObject, 350, 50);

        // 우측 끝 spacer
        var spacer = NewUI("Spacer", topRow.transform);
        var spLE = spacer.GetOrAddComponent<LayoutElement>();
        spLE.flexibleWidth = 1;

        var exitBtn = NewButton("ExitButton", topRow.transform, "EXIT", new Color(0.55f, 0.2f, 0.2f), Color.white);
        SetPreferredSize(exitBtn.gameObject, 140, 60);

        // === 중앙: 5좌석 ===
        var seatsRow = NewUI("SeatsRow", content.transform);
        SetAnchors(seatsRow, new Vector2(0, 0.5f), new Vector2(1, 0.5f), new Vector2(0.5f, 0.5f));
        var seatsRT = seatsRow.GetComponent<RectTransform>();
        seatsRT.sizeDelta = new Vector2(-40, 600);
        seatsRT.anchoredPosition = new Vector2(0, 0);
        var seatsLayout = seatsRow.AddComponent<HorizontalLayoutGroup>();
        seatsLayout.spacing = 10;
        seatsLayout.padding = new RectOffset(20, 20, 0, 0);
        seatsLayout.childControlWidth = true;
        seatsLayout.childControlHeight = true;
        seatsLayout.childForceExpandWidth = true;
        seatsLayout.childForceExpandHeight = true;

        for (int i = 0; i < 5; i++)
            BuildSeat(i, seatsRow.transform);

        // === 인디케이터 (NPC 계산 중) ===
        var indicator = NewText("ThinkingIndicator", content.transform, "● ● ●  THINKING...", 32, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.2f));
        SetAnchors(indicator.gameObject, new Vector2(0.5f, 0), new Vector2(0.5f, 0), new Vector2(0.5f, 0));
        var indRT = indicator.GetComponent<RectTransform>();
        indRT.sizeDelta = new Vector2(400, 60);
        indRT.anchoredPosition = new Vector2(0, 200);
        indicator.gameObject.SetActive(false);

        // === 하단 베팅 패널 ===
        var bettingPanel = NewUI("BettingPanel", content.transform);
        SetAnchors(bettingPanel, new Vector2(0, 0), new Vector2(1, 0), new Vector2(0.5f, 0));
        var bpRT = bettingPanel.GetComponent<RectTransform>();
        bpRT.sizeDelta = new Vector2(-40, 100);
        bpRT.anchoredPosition = new Vector2(0, 70);
        var bpLayout = bettingPanel.AddComponent<HorizontalLayoutGroup>();
        bpLayout.spacing = 20;
        bpLayout.childAlignment = TextAnchor.MiddleCenter;
        bpLayout.childForceExpandWidth = false;
        bpLayout.childForceExpandHeight = true;
        bpLayout.childControlWidth = false;
        bpLayout.childControlHeight = true;

        AddBetButton(bettingPanel.transform, "CallButton",  "CALL (1)",   new Color(0.3f, 0.5f, 0.8f));
        AddBetButton(bettingPanel.transform, "HalfButton",  "HALF (2)",   new Color(0.8f, 0.6f, 0.2f));
        AddBetButton(bettingPanel.transform, "DieButton",   "FOLD (3)",   new Color(0.5f, 0.5f, 0.5f));
        AddBetButton(bettingPanel.transform, "AllInButton", "ALL-IN (4)", new Color(0.8f, 0.2f, 0.2f));

        SaveAsPrefab(root, POPUP_PREFAB_PATH, "UI_GamblingPopup");
        Object.DestroyImmediate(root);
    }

    static void BuildSeat(int idx, Transform parent)
    {
        var seat = NewImage($"Seat{idx}_Container", parent, new Color(0.13f, 0.18f, 0.13f, 0.95f));
        var layout = seat.AddComponent<VerticalLayoutGroup>();
        layout.spacing = 6;
        layout.padding = new RectOffset(10, 10, 10, 10);
        layout.childControlWidth = true;
        layout.childForceExpandWidth = true;
        layout.childControlHeight = false;
        layout.childForceExpandHeight = false;

        var name = NewText($"Seat{idx}_Name", seat.transform, $"Seat {idx}", 22, TextAlignmentOptions.Center, Color.white);
        SetPreferredHeight(name.gameObject, 32);

        var money = NewText($"Seat{idx}_Money", seat.transform, "$0", 20, TextAlignmentOptions.Center, new Color(0.7f, 1f, 0.7f));
        SetPreferredHeight(money.gameObject, 28);

        var hand = NewUI("HandContainer", seat.transform);
        SetPreferredHeight(hand, 140);
        var hLayout = hand.AddComponent<HorizontalLayoutGroup>();
        hLayout.spacing = 4;
        hLayout.padding = new RectOffset(2, 2, 2, 2);
        hLayout.childAlignment = TextAnchor.MiddleCenter;
        hLayout.childControlWidth = false;
        hLayout.childControlHeight = false;
        hLayout.childForceExpandWidth = false;
        hLayout.childForceExpandHeight = false;

        var action = NewText($"Seat{idx}_Action", seat.transform, string.Empty, 18, TextAlignmentOptions.Center, new Color(1f, 0.85f, 0.4f));
        SetPreferredHeight(action.gameObject, 26);
    }

    static void AddDot(Transform parent, string name)
    {
        var go = NewImage(name, parent, Color.gray);
        SetSize(go, 28, 28);
        var le = go.GetOrAddComponent<LayoutElement>();
        le.preferredWidth = 28;
        le.preferredHeight = 28;
    }

    static void AddBetButton(Transform parent, string name, string label, Color bg)
    {
        var go = NewButton(name, parent, label, bg, Color.white);
        var le = go.GetOrAddComponent<LayoutElement>();
        le.preferredWidth = 220;
        le.preferredHeight = 80;
    }

    // --- 헬퍼 ---

    static GameObject NewUI(string name, Transform parent = null)
    {
        var go = new GameObject(name, typeof(RectTransform));
        if (parent != null) go.transform.SetParent(parent, false);
        return go;
    }

    static GameObject NewImage(string name, Transform parent, Color color)
    {
        var go = NewUI(name, parent);
        var img = go.AddComponent<Image>();
        img.color = color;
        return go;
    }

    static TMP_Text NewText(string name, Transform parent, string text, int fontSize, TextAlignmentOptions align, Color color)
    {
        var go = NewUI(name, parent);
        var t = go.AddComponent<TextMeshProUGUI>();
        t.text = text;
        t.fontSize = fontSize;
        t.alignment = align;
        t.color = color;
        t.raycastTarget = false;
        return t;
    }

    static GameObject NewButton(string name, Transform parent, string label, Color bg, Color labelColor)
    {
        var go = NewImage(name, parent, bg);
        var btn = go.AddComponent<Button>();
        btn.targetGraphic = go.GetComponent<Image>();
        var colors = btn.colors;
        colors.disabledColor = new Color(bg.r * 0.4f, bg.g * 0.4f, bg.b * 0.4f, 0.5f);
        btn.colors = colors;
        var labelGo = NewText("Label", go.transform, label, 24, TextAlignmentOptions.Center, labelColor);
        Stretch(labelGo.gameObject);
        return go;
    }

    static void Stretch(GameObject go)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = Vector2.zero;
        rt.anchorMax = Vector2.one;
        rt.offsetMin = Vector2.zero;
        rt.offsetMax = Vector2.zero;
    }

    static void SetSize(GameObject go, float w, float h)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.sizeDelta = new Vector2(w, h);
    }

    static void SetAnchors(GameObject go, Vector2 min, Vector2 max, Vector2 pivot)
    {
        var rt = go.GetComponent<RectTransform>();
        rt.anchorMin = min;
        rt.anchorMax = max;
        rt.pivot = pivot;
    }

    static void SetPreferredHeight(GameObject go, float h)
    {
        var le = go.GetOrAddComponent<LayoutElement>();
        le.preferredHeight = h;
    }

    static void SetPreferredSize(GameObject go, float w, float h)
    {
        var le = go.GetOrAddComponent<LayoutElement>();
        le.preferredWidth = w;
        le.preferredHeight = h;
    }

    // --- 저장 + Addressables ---

    static void SaveAsPrefab(GameObject root, string path, string address)
    {
        string dir = Path.GetDirectoryName(path);
        if (!Directory.Exists(dir)) Directory.CreateDirectory(dir);
        PrefabUtility.SaveAsPrefabAsset(root, path);
        AssetDatabase.ImportAsset(path);

        var settings = AddressableAssetSettingsDefaultObject.Settings;
        if (settings == null)
        {
            Debug.LogWarning("[GamblingPrefabBuilder] AddressableAssetSettings not found");
            return;
        }

        var group = settings.FindGroup(ADDRESSABLES_GROUP);
        if (group == null)
        {
            group = settings.CreateGroup(ADDRESSABLES_GROUP, false, false, false, null,
                typeof(BundledAssetGroupSchema), typeof(ContentUpdateGroupSchema));
        }

        string guid = AssetDatabase.AssetPathToGUID(path);
        if (string.IsNullOrEmpty(guid))
        {
            Debug.LogWarning($"[GamblingPrefabBuilder] {path} not imported, skip Addressables");
            return;
        }

        var entry = settings.CreateOrMoveEntry(guid, group, false, false);
        entry.address = address;
        Debug.Log($"[GamblingPrefabBuilder] {address} → {path}");
    }
}
#endif
