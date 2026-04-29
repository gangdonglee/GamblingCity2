# GamblingCity2 코드 스타일 규칙

> 레퍼런스 프로젝트(`SlimeMaster`, `M2`)의 패턴을 분석하여 정리한 GamblingCity2 전용 Unity / C# 코드 스타일 가이드.
> 모든 신규 코드는 본 문서를 따른다. 충돌이 있을 경우 본 문서가 우선한다.

---

## 1. 폴더 구조

Unity `Assets` 하위는 `@` 프리픽스로 핵심 폴더를 우선 정렬한다.

```
Assets/
├── @Scripts/
│   ├── Contents/        # 게임 콘텐츠 로직 (스킬, 데미지 계산 등)
│   ├── Controllers/     # MonoBehaviour 컨트롤러 (Creature, Projectile, Camera)
│   │   ├── Creature/
│   │   └── ...
│   ├── Data/            # 데이터 클래스, ScriptableObject, JSON 파싱 모델
│   ├── Managers/
│   │   ├── Core/        # DataManager, PoolManager, ResourceManager, SceneManagerEx, SoundManager, UIManager
│   │   ├── Contents/    # GameManager, ObjectManager, EventManager 등 게임 로직 매니저
│   │   └── Managers.cs  # 싱글톤 진입점
│   ├── Scenes/          # 씬 단위 로직(Init 스크립트 등)
│   ├── UI/
│   │   ├── Popup/
│   │   ├── Scene/
│   │   ├── SubItem/
│   │   ├── Toast/
│   │   ├── WorldSpace/
│   │   ├── UI_Base.cs
│   │   └── UI_EventHandler.cs
│   ├── Utils/           # Define.cs, Util.cs, Extension.cs
│   ├── Editor/          # 에디터 전용
│   └── DevTool/         # 개발자 치트/툴
├── @Resources/          # Addressables 라벨 대상 리소스
├── @Scenes/
└── ...
```

규칙:
- 매니저는 반드시 `Core` / `Contents` 두 분류 중 하나에 속한다.
- UI 프리팹 스크립트는 역할에 따라 `Popup`, `Scene`, `SubItem`, `Toast`, `WorldSpace` 폴더로 분리한다.
- 클래스 이름과 파일 이름은 1:1 일치시킨다.

---

## 2. 네이밍 규칙

| 대상 | 규칙 | 예시 |
|------|------|------|
| 클래스/구조체 | `PascalCase` | `GameManager`, `UI_Base` |
| 인터페이스 | `IPascalCase` | `IDamageable` |
| 메서드 | `PascalCase` | `OnClickStartButton`, `RefreshUI` |
| public 속성 | `PascalCase` | `public int Hp { get; set; }` |
| public 필드 | `PascalCase` | `public ObjectType ObjectType` |
| private 필드 | `_camelCase` | `_init`, `_popupStack` |
| `static` private 필드 | `s_camelCase` | `s_instance` |
| 상수 (`const` / `static readonly`) | `UPPER_SNAKE_CASE` | `MAX_STAMINA`, `KNOCKBACK_TIME` |
| 로컬 변수, 매개변수 | `camelCase` | `int loadCount`, `string key` |
| Enum 타입 | `EPascalCase` 권장 (M2 스타일) | `EScene`, `ESound`, `EItemType` |
| Enum 멤버 | `PascalCase` | `Idle`, `Moving`, `OnDamaged` |
| 코루틴 | `Co` 프리픽스 | `CoCloseToastUI`, `CoCheckContinue` |
| 이벤트 핸들러 | `On` 프리픽스 | `OnClickButton`, `OnTimeScaleChanged` |
| UI 클래스 | `UI_` 프리픽스 | `UI_BattlePopup`, `UI_InventoryItem` |

추가 사항:
- bool 변수는 `is`, `has`, `can` 등으로 시작한다. (`isClear`, `_isInit`, `IsMonitored`)
- 컬렉션 변수에는 자료구조 힌트를 붙인다. (`Dictionary<int, T>` → `DicXxx`, `List<T>` → `XxxList` 또는 의미가 명확하면 복수형)

---

## 3. 싱글톤 매니저 패턴

`Managers.cs`는 게임 전역 진입점이며 다음 패턴을 따른다.

```csharp
public class Managers : MonoBehaviour
{
    private static Managers s_instance;
    public static Managers Instance { get { Init(); return s_instance; } }

    #region Contents
    private GameManager _game = new GameManager();
    public static GameManager Game { get { return Instance?._game; } }
    #endregion

    #region Core
    private DataManager _data = new DataManager();
    public static DataManager Data { get { return Instance?._data; } }
    #endregion

    public static void Init()
    {
        if (s_instance == null)
        {
            GameObject go = GameObject.Find("@Managers");
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
            }
            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Managers>();
            // 매니저 초기화
            s_instance._sound.Init();
        }
    }

    public static void Clear() { /* 씬 전환 시 정리 */ }
}
```

규칙:
- 매니저는 항상 `Managers.XXX` 정적 접근으로 사용한다. 다른 클래스에서 자체적으로 싱글톤을 만들지 않는다.
- 신규 매니저 추가 시 `Core`/`Contents` 영역(`#region`) 안에 동일 형식으로 등록한다.
- `MonoBehaviour`가 필요한 매니저는 `go.AddComponent<>()`로 등록 (예: `TimeManager`).
- 외부에서 매니저를 `new`로 생성 금지. 반드시 `Managers.Init()`을 통해 생성된다.

---

## 4. UI 시스템

### 4.1 UI_Base 패턴

모든 UI 클래스는 `UI_Base`를 상속하며 enum 기반 바인딩을 사용한다.

```csharp
public class UI_BattlePopup : UI_Popup
{
    #region enum
    enum GameObjects { ContentObject, RedDotObject }
    enum Buttons { StartButton, CloseButton }
    enum Texts { TitleText, CostText }
    enum Images { BgImage }
    #endregion

    protected override void Awake()
    {
        base.Awake();

        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));
        BindImages(typeof(Images));

        GetButton((int)Buttons.StartButton).gameObject.BindEvent(OnClickStartButton);
        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(OnClickCloseButton);
    }

    void OnClickStartButton(PointerEventData evt) { /* ... */ }
}
```

규칙:
- enum 이름은 `GameObjects`, `Buttons`, `Texts`, `Images`, `Toggles`, `Sliders` 처럼 **타입 복수형**으로 통일한다.
- enum 멤버 이름은 **하이라키의 GameObject 이름과 정확히 일치**해야 자동 바인딩된다.
- 바인딩 후 접근은 `Get*((int)Enum.Member)` 형태로 캐스팅한다.
- 이벤트 등록은 `gameObject.BindEvent(OnXxx, ETouchEvent.Click)` 확장 메서드를 사용한다. `Button.onClick.AddListener` 직접 사용 금지.

### 4.2 UI 호출

| 용도 | 호출 |
|------|------|
| 씬 UI 표시 | `Managers.UI.ShowSceneUI<UI_GameScene>()` |
| 팝업 표시 | `Managers.UI.ShowPopupUI<UI_BattlePopup>()` |
| 팝업 닫기 | `Managers.UI.ClosePopupUI()` 또는 `ClosePopupUI(this)` |
| 토스트 | `Managers.UI.ShowToast("메시지")` |
| 서브 아이템 | `Managers.UI.MakeSubItem<UI_InventoryItem>(parent)` |

- 팝업은 스택 기반으로 관리되며, 게임 씬에서 팝업이 열려 있으면 자동으로 `Time.timeScale = 0`이 되도록 설계한다.

---

## 5. Define / Util / Extension

### 5.1 Define.cs
- 게임 전역 상수, enum, 데이터 ID, 색상 코드 등을 모은다.
- 카테고리별 `#region`으로 묶는다. (`#region 데이터아이디`, `#region 가챠 확률`, `#region Enum`)
- 매직 넘버(예: 데이터 ID, 거리, 시간) 사용 금지 → 반드시 `Define`에 상수로 등재.
- enum은 가능한 한 `E` 프리픽스를 붙인 이름으로 통일한다.

### 5.2 Util.cs
정적 헬퍼 메서드 모음. 반드시 다음 메서드를 갖춘다(필요 시 추가).

```csharp
public static T GetOrAddComponent<T>(GameObject go) where T : Component;
public static GameObject FindChild(GameObject go, string name = null, bool recursive = false);
public static T FindChild<T>(GameObject go, string name = null, bool recursive = false) where T : Object;
public static Color HexToColor(string color);
public static T ParseEnum<T>(string value);
```

### 5.3 Extension.cs
확장 메서드 전용. 다음 패턴을 권장.

```csharp
public static T GetOrAddComponent<T>(this GameObject go) where T : Component;
public static void BindEvent(this GameObject go, Action<PointerEventData> action, ETouchEvent type = ETouchEvent.Click);
public static void DestroyChildren(this Transform t);
public static bool IsValid(this GameObject go);
```

---

## 6. 리소스 / 풀링

- 리소스 로드는 항상 `Managers.Resource.Load<T>(key)` / `Managers.Resource.Instantiate(key, parent, pooling)` 사용.
- 직접 `Resources.Load`, `Object.Instantiate` 사용 금지 (풀링/Addressables 우회 방지).
- 빈번하게 생성/파괴되는 오브젝트(투사체, 데미지 폰트, 이펙트 등)는 `pooling: true`로 생성하고 반환은 `Managers.Resource.Destroy(go)`를 사용한다.
- Addressables 비동기 로드: `Managers.Resource.LoadAsync<T>(key, callback)`.

---

## 7. 컨트롤러(Creature 등) 패턴

```csharp
public class BaseController : MonoBehaviour
{
    public ObjectType ObjectType { get; protected set; }
    bool _init = false;

    void Awake() { Init(); }

    public virtual bool Init()
    {
        if (_init) return false;
        _init = true;
        return true;
    }
}
```

- 모든 게임 오브젝트의 베이스가 되며, 파생 클래스는 `Init()`을 override해 자기 초기화 수행 후 `base.Init()` 결과를 체크한다.
- `Awake → Init` 흐름을 깨지 않는다.

---

## 8. 데이터 / 세이브

- 게임 영구 데이터는 `[Serializable]` 클래스로 정의하고 `GameManager`에 보관한다.
- 직렬화는 `Newtonsoft.Json` 사용을 표준으로 한다.
- 데이터 시트는 `DataManager`에서 한 번에 로드하고 `Dic{Type}` 형태의 딕셔너리로 노출한다. (`Managers.Data.StageDic[1]`)

---

## 9. 코드 포매팅

- 들여쓰기는 **공백 4칸**.
- 중괄호는 **새 줄(Allman 스타일)**.
- `if/else`, `for`, `while`은 한 줄이라도 가능한 한 중괄호를 생략하지 말고, 단일 라인 조기 리턴은 허용:
  ```csharp
  if (component == null) return null;
  ```
- 하나의 메서드는 가능한 한 화면 한 페이지를 넘지 않게 한다. 길어지면 `private` 헬퍼로 분리.
- `#region`을 사용해 다음 단위로 묶는다: `enum`, `Lifecycle`, `Init`, `Refresh`, `Event`, `임시`.

---

## 10. 주석

- 주석은 한국어 사용. 다만 외부 라이브러리 인터페이스/공개 API는 영문 XML 주석을 권장.
- "왜(Why)"를 적는다. "무엇(What)"은 코드와 식별자로 표현한다.
- TODO/FIXME 형식: `// TODO 발급담당: 내용`.
- 임시 코드/하드코딩 영역은 `#region 임시`로 감싸 향후 정리 추적이 쉽도록 한다.

---

## 11. 이벤트 / 코루틴

- 이벤트 발행은 `Managers.Event.AddEvent(EEventType.X, Handler)` / `RemoveEvent` 패턴 권장. UI에서는 `OnEnable / OnDisable`에서 짝을 맞춘다.
- 코루틴 메서드는 `Co` 프리픽스. 시작은 가능한 한 `CoroutineManager.StartCoroutine(...)` 또는 매니저 내부 헬퍼를 사용한다.
- C# `event Action` 사용 시 `+=` 전에 `-=` 하여 중복 등록을 방지한다 (UI_Base.BindEvent와 동일 패턴).

---

## 12. 금지 사항

- `GameObject.Find` 빈번한 호출 금지. (런타임 1회 또는 매니저 초기화용으로만 허용)
- `Camera.main` 빈번한 호출 금지. 캐싱 후 사용.
- 매직 넘버, 매직 스트링 금지. → `Define.cs` 또는 `const`로 승격.
- `public` 필드 남용 금지. 외부 노출은 `{ get; private set; }` 또는 메서드를 통해 한다.
- UGUI Button의 인스펙터 `OnClick` 직접 연결 금지. 코드 바인딩(`BindEvent`)으로 통일.
- 매니저를 우회한 직접 `Resources.Load` / `Instantiate` / `Destroy` 사용 금지.

---

## 13. 신규 기능 체크리스트

새 기능을 추가할 때 본 항목을 점검한다.

- [ ] 폴더 위치가 본 문서 §1과 일치하는가?
- [ ] 클래스/파일 이름과 네이밍이 §2와 일치하는가?
- [ ] 매니저 추가 시 `Managers.cs`에 등록되었는가?
- [ ] UI는 `UI_Base` 상속 + enum 바인딩 패턴인가?
- [ ] 상수/ID는 `Define.cs`에 등재되었는가?
- [ ] 리소스/풀링은 `Managers.Resource`/`Managers.Pool`을 통하는가?
- [ ] 이벤트 등록 해제 짝이 맞는가? (`OnEnable`/`OnDisable`)
- [ ] 디버그 로그 / 임시 코드는 `#region 임시`로 표시했는가?
