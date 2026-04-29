# CLAUDE.md

이 레포에서 일하기 시작할 때 가장 먼저 보는 가이드. Claude Code가 매 세션 자동 로드.

## 0) 작업 시작 전 읽기 순서

1. **이 파일** — 룰/스타일/워크플로우
2. **[DEV_PLAN.md](DEV_PLAN.md)** — Phase별 개발 로드맵 + 확정 결정값. 작업이 어느 Phase에 해당하는지 먼저 식별 후 진행
3. [Docs/CodeStyle.md](Docs/CodeStyle.md) — 코드 스타일/네이밍/매니저 패턴 (레퍼런스 기반). 본 CLAUDE.md와 충돌 시 본 파일 우선
4. [Docs/Framework.md](Docs/Framework.md) — 현재 구현된 프레임워크 사용 가이드 (Manager/UI/도박 시스템 진입점, 미구현 TODO 목록)
5. [기획서/도박도시_Unity_기획서.md](기획서/도박도시_Unity_기획서.md) — Unity 구현 관점 기획서 (정리본). 시스템/UI/규칙 작업 시 1차 참조
6. [기획서/도박도시 (2).DOCX](기획서/도박도시%20(2).DOCX) — 게임 기획서 원본 (단일 출처). 정리본과 충돌 시 원본 우선
7. [기획서/docx_text.txt](기획서/docx_text.txt) — DOCX 추출 텍스트 (검색·인용용)
8. 레퍼런스 (필요 시 패턴 확인용): `E:/claudeProject/reference/SlimeMaster`, `E:/claudeProject/reference/14)_Pet,_Wing,_Synthesis/M2`
9. 트랙별 작업 계획서가 있다면 해당 파일 (없으면 신규 작성)

---

## 1) 프로젝트 기본

- **이름:** 도박도시 (Gambling City) / 인게임 명칭: 갬블 파라다이스 시티 (Gamble Paradise City)
- **기획자:** 손종현
- **장르:** 3D 오픈 월드 + 사행성(도박) 게임
- **타겟 플랫폼:** PC (해상도 1920×1080)
- **프레임:** 30 FPS 기준으로 모션 제작
- **엔진:** Unity **2022.3.38f1 LTS** (Built-in Render Pipeline)
- **언어:** C# (.NET Standard 2.1)
- **렌더 파이프라인:** Built-in (URP/HDRP 전환은 별도 confirm 후)
- **현재 상태:** SlimeMaster/M2 레퍼런스 패턴 기반 베이스 프레임워크 구축 완료 (53개 C#). 실제 콘텐츠/데이터 시트/프리팹은 미작성. 상세는 [Docs/Framework.md](Docs/Framework.md) §11 TODO 참조

## 2) 게임 컨셉 요약 (기획서 기반)

- **테마:** 동생의 자살 원인을 쫓아 갬블 파라다이스 시티로 향한 주인공이 도박꾼들과 얽히며 진실을 추적하는 누아르 스토리
- **나라별 도박 차별화:** 중국=마작, 미국=슬롯머신, 한국=화투, 일본=친치로(주사위). 트럼프 카드(포커/블랙잭/로우 하이)는 어느 나라에서나 가능
- **핵심 루프:** 도박으로 돈 따기 → 집/차/아이템 구매 → 스킬·친밀도 성장 → 메인/서브 미션 진행 → 새 구역 개방
- **금액 기반 구역 제약:** 콜 구역 / 하프 구역 / 올인 구역 (최대 소지 금액 제약 + 경찰 매수 시스템)

## 3) 핵심 시스템 (기획서에서 가져온 결정값)

### 명성도
- 4단계 문양: ♣ 0~99 / ♥ 100~199 / ◆ 200~299 / ♠ 300~399
- 게이지는 원형, 시계 반대 방향으로 차오름

### 타짜 스킬 (3종)
| 스킬 | 효과 | 들킬 확률 |
|---|---|---|
| 설계자 | 내가 딜러일 때 패를 원하는 조합으로 배치 | 20% |
| 관전자 | 내 패 1장을 숨겨서 다음 판에 사용 | 10% |
| 마술사 | 내가 딜러일 때 마킹된 카드로 바꿔치기 | 30% |

레벨별 지속 턴/사용 횟수/족보 범위는 기획서 「스킬과 레벨」 섹션 표 참조.

### 도박 게임
- **포커**: 4장 시작 → 1장 버리고 1장 오픈 → 베팅 → 추가 카드 패턴 반복. 족보 13단계(로얄 스트레이트 플러쉬 ~ 탑)
- **블랙잭**: 21 초과 금지, 딜러는 16↓ 무조건 받기 / 17↑ 못 받음
- **베팅 용어:** 콜 / 하프(판돈 50%) / 올인 / 다이

### 도박꾼(NPC)
- 구역당 5명, 친밀도 최대 100, 50↑ 시 팀 가능, 20↓ 시 팀 이탈
- 성격 5종: 측은함 / 과감함 / 매력적 / 신용자 / 사기꾼 — 각각 친밀도 상승/하락 트리거 다름
- 도박꾼도 스킬 보유 (레벨당 +3 스킬 포인트)

### 의심도 (도박장 내)
- 스킬 들킬 때마다 +1 (최대 3)
- 1: 노란불 / 2: 빨간불 / 3: 가진 돈 몰수 + 10분간 입장 불가

### 베팅 확률 표
- 받은 카드 4/5/6/7장, 낮은 판돈/높은 판돈으로 분기 → 족보별 콜/하프/올인/다이 확률 테이블 (기획서 도박장 NPC 규칙 섹션)
- **NPC AI 구현 시 이 테이블을 그대로 단일 출처로 사용**. 코드에 박지 말고 ScriptableObject(또는 CSV) 데이터 에셋으로 분리

## 4) 캐릭터 (메인)

| 이름 | 신장 | 체격 | 특징 |
|---|---|---|---|
| 주인공 | 178cm | 건장 | 검은 정장, 투블럭, 호감형 얼굴 |
| 와투 | 170cm | 마른 | 화려한 하와이 의상, 노란 올백 |
| Gram | 182cm | 건장 | 붉은 셔츠+검은 정장, 우측 눈가 흉터, 검은 올백, 갈색 선글라스 |
| Max | 171cm | 뚱뚱 | 붉은 정장, 검은 선글라스, 흑인, 붉은 땋은 머리, 큰 금 목걸이 |

## 5) 조작 (PC)

| 키 | 기능 | 비고 |
|---|---|---|
| WASD | 이동 | 길게 누르면 해당 방향 사람 패 보기 (도박 중) |
| Shift | 뛰기 토글 | |
| E | 상호작용 | |
| F | 차량 탑승/하차, 도박 나가기 | |
| 1/2/3/4 | 콜/하프/다이/올인 베팅 | |
| TAB | 스킬 탭 | |
| T | 삐삐 | |
| M | 맵 | |
| K | 스킬 페이지 | |
| ESC | 메뉴 | |

입력은 신규 Input System이 아닌 **기본 InputManager** 사용 (현재 프로젝트 설정 기준). 변경 시 confirm.

## 6) Unity 폴더 구조 (레퍼런스 패턴 - SlimeMaster/M2 스타일)

`@` prefix 폴더는 알파벳 정렬 최상단으로 올라옴 → 핵심 폴더 우선 노출.

```
Assets/
  @Scripts/
    Contents/          # 도메인 로직 (plain C#) - Card, Gambling(Poker/Blackjack), Skill
      Card/
      Gambling/
      Skill/
    Controllers/       # MonoBehaviour 게임 오브젝트 컨트롤러
      Creature/        # CreatureController, PlayerController, GamblerController
      Vehicle/
    Data/              # GameData, SaveData, DTO (DataDefinitions.cs)
    DevTool/           # 치트, 디버그 UI
    Editor/            # 에디터 전용
    Managers/
      Core/            # Data, Pool, Resource, Scene, Sound, UI, Save, Input
      Contents/        # Game, Player, Gambling, NPC, Mission, Economy,
      #                  Skill, Map, Vehicle, Inventory, Event, Coroutine
      Managers.cs      # 싱글톤 진입점
    Scenes/            # BaseScene + TitleScene/GameScene/LoadingScene
    UI/
      Popup/           # UI_XxxPopup
      Scene/           # UI_TitleScene, UI_GameScene
      SubItem/         # 슬롯 아이템 등 재사용 UI
      Toast/
      WorldSpace/
      UI_Base.cs
      UI_EventHandler.cs
    Utils/             # Define.cs, Util.cs, Extension.cs
  @Resources/          # Addressables 라벨 대상 리소스
  @Scenes/             # Unity 씬 파일 (.unity)
  ThirdParty/          # 외부 에셋 (절대 @Scripts 안에 섞지 않음)
```

규칙:
- **`@Scripts` 밖에 게임 코드 두지 않음.** ThirdParty와 분리
- **씬 파일은 `@Scenes/` 한 곳.** 루트 `Assets/Scenes`는 비워둠
- 매니저는 `Core` / `Contents` 둘 중 하나에 속한다 ([Docs/CodeStyle.md §1](Docs/CodeStyle.md))

## 7) C# / Unity 코드 컨벤션 (레퍼런스 스타일)

상세는 [Docs/CodeStyle.md](Docs/CodeStyle.md). 핵심 요약만 여기.

### 네임스페이스
- **사용하지 않음** (SlimeMaster/M2 레퍼런스 패턴). 클래스 이름이 곧 전역 식별자.
- 충돌 위험은 `UI_` / `EXxx` / `Xxx_Manager` 등 **prefix/suffix 컨벤션**으로 회피

### 명명
- **클래스/메서드/프로퍼티:** PascalCase (`GameManager`, `RefreshUI`)
- **로컬/매개변수:** camelCase
- **private 필드:** `_camelCase` (`_init`, `_popupStack`)
- **static private:** `s_camelCase` (`s_instance`)
- **상수 (`const` / `static readonly`):** `UPPER_SNAKE_CASE` (`MAX_STAMINA`, `KNOCKBACK_TIME`) — 레퍼런스 컨벤션 따름
- **이벤트:** `OnXxx`
- **인터페이스:** `IXxx`
- **enum:** `EPascalCase` 권장 (`EScene`, `EBettingAction`), 멤버는 `PascalCase`
- **UI 클래스:** `UI_` prefix (`UI_BattlePopup`)
- **코루틴:** `Co` prefix (`CoCheckContinue`)

### 매니저 패턴 (필수)
- 모든 전역 시스템은 **`Managers.XXX` 정적 접근**으로만 사용 (`Managers.Game.Money` 등)
- 매니저 추가 시 `Managers.cs` Core/Contents 영역에 등록
- 자체 싱글턴 만들지 않음 — `Managers.Init()` 통해서만 생성

### MonoBehaviour vs Plain C#
- **MonoBehaviour는 Unity 수명/씬과 닿는 곳만** — Controllers, UI, Managers의 일부 (`TimeManager`, `CoroutineManager`)
- **게임 룰(족보 판정, 베팅 확률, 친밀도 계산)은 plain C#** — `Contents/` 하위. EditMode 테스트 가능하게
- `Update()`에서 매 프레임 비싼 작업 금지

### UI 패턴 (필수)
- 모든 UI는 `UI_Base` 상속 + **enum 바인딩**:
  ```csharp
  enum GameObjects { ContentObject }
  enum Buttons     { CloseButton }
  BindObjects(typeof(GameObjects));
  GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());
  ```
- enum 멤버 이름 = 프리팹 GameObject 이름 (정확히 일치)
- `Button.onClick.AddListener` 직접 사용 금지 → `BindEvent` 통일

### 데이터 / 시트
- 게임 영구 데이터는 `[Serializable]` + `Newtonsoft.Json` (또는 `JsonUtility`) 직렬화
- 기획서 표 데이터(베팅 확률표, 친밀도, 가격 등):
  - **현재 베이스는 코드 상수/Dictionary로 보유** (예: [PokerBettingTable.cs](Assets/@Scripts/Contents/Gambling/PokerBettingTable.cs))
  - **시트 분량이 커지면 ScriptableObject 또는 JSON으로 분리** — `DataManager` 가 로드해 `Dictionary<int, XxxData>` 형태로 노출 (DTO는 [DataDefinitions.cs](Assets/@Scripts/Data/DataDefinitions.cs))
  - 하드코딩이 허용되는 기준: 코드 옆에 두는 게 가독성·유지보수에 더 나은 작은 표
- 매직 넘버/매직 스트링 금지 → `Define.cs`로 승격

### 리소스 / 풀링
- **`Resources.Load` / `Object.Instantiate` 직접 사용 금지** — 항상 `Managers.Resource.Load<T>()` / `Managers.Resource.Instantiate(key, parent, pooling)` 경유
- 빈번 생성/파괴는 `pooling: true`, 반환은 `Managers.Resource.Destroy(go)`
- Addressables 비동기: `Managers.Resource.LoadAsync<T>(key, callback)`

### 직렬화 / 인스펙터
- 인스펙터 노출은 `[SerializeField] private` 우선. `public` 필드 남용 금지
- `{ get; private set; }` 또는 메서드를 통해 노출
- `[Tooltip]` 적극 활용

### `GameObject.Find` / `Camera.main`
- `GameObject.Find`는 **매니저 초기화 시 1회만 허용** (예: `@Managers`, `@UI_Root` 루트 검색)
- `Camera.main` 빈번 호출 금지 → 캐싱

### 어셈블리 정의 (asmdef)
- 컴파일 시간 단축 시 도입. 현재 베이스는 단일 어셈블리 (도입 시 사용자 confirm)

### 주석
- **새 시스템은 기획서 어느 섹션을 구현하는지 짧은 주석 1줄** (예: `// 기획서: 의심도 시스템`)
- XML 주석(`///`)은 공개 API 또는 비자명한 동작에만
- 한국어 주석 OK, 코드 식별자는 영어
- "왜(Why)"를 적는다. "무엇(What)"은 코드와 식별자로
- 임시 코드/하드코딩은 `#region 임시`로 묶어 추적 가능하게

### 금지/회피
- `using UnityEngine.Random` 직접 호출보다 시드 가능한 RNG 래퍼 권장 (도박 시뮬·테스트용)
- `Resources/` 폴더 신규 사용 지양 — Addressables 또는 매니저 경유
- `Coroutine` vs `async/await`: Unity 객체 수명 의식해서 선택. async는 `CancellationToken` 필수
- 매니저를 우회한 직접 리소스 로드/파괴 금지

## 8) 응답 스타일

- **한국어**, 간결하게. 5줄 안에 끝낼 수 있으면 그렇게.
- **emoji 안 씀** (사용자 명시 요청 시만)
- **표 형식** 적극 활용 — 비교/옵션/값 정리
- **결정이 필요한 작업**:
  ```
  옵션 N개 + 권장값 명시
  → 사용자 confirm → 즉시 구현
  ```
- **답변에 후속 작업 자동 제안 금지** (사용자가 "다음 할 일?" 물어볼 때만)
- **불필요한 수식어/사과/배경설명 금지**. 결과·결정·다음 액션만.

## 9) 워크플로우

### 큰 변경 (새 시스템, 새 씬, 새 ScriptableObject 종류, 패키지 추가)
1. 기획서 해당 섹션 재확인 — 결정값이 명시되어 있는지
2. 결정값 누락 시 사용자에게 옵션 제시 + 권장값 → confirm
3. 즉시 구현 (코드 + ScriptableObject 정의 + 테스트 .asset 1개)
4. Unity Editor에서 사용자 검증
5. 커밋 (사용자 요청 시)

### 작은 변경
1. 바로 구현 + 검증
2. 커밋 (요청 시)

### Unity 특수 주의
- **씬/프리팹/ScriptableObject `.asset` 수정**은 바이너리성이 강해 머지 충돌 까다로움 → 한 번에 한 작업자만 만지는 걸 전제. 동시 수정이 필요하면 사전 분리 설계
- **메타파일(`.meta`)은 항상 같이 커밋**. .gitignore에서 빠지지 않게 주의
- **패키지 추가는 사용자 confirm 후.** `manifest.json` 임의 변경 금지

### 커밋 룰
- **사용자가 "커밋해" 명시할 때만** — 자동 커밋 금지
- **Co-Authored-By 트레일러 안 씀**
- **푸시는 사용자가 "푸시해" 명시할 때만**

## 10) 절대 안 하는 것

- **계획서/응답에 사용자가 안 정한 옵션 임의 추가 금지**
- **기획서에 명시된 수치(확률표/가격/효과치)를 임의 변경 금지** — 변경 필요 시 반드시 confirm
- **기획서 표 데이터는 단일 소스로 유지** — 코드 상수든 SO든 한 곳에만. 같은 표를 여러 파일에 복제 금지
- **`Managers` 우회 금지** — 직접 `Resources.Load`/`Object.Instantiate`/자체 싱글턴 만들지 않음
- **URP/HDRP/Input System/Addressables 등 큰 패키지 임의 도입 금지** — 각각 별도 confirm
- **Unity 버전 임의 업그레이드 금지**
- 백워드 호환 hack, 미사용 변수에 _ prefix 같은 군더더기 금지
- 한 줄 코멘트 외 다중 라인 docstring 금지
- 사용자가 안 시킨 리팩터/cleanup 금지
- 의문 있을 땐 작업 진행 전에 짧게 confirm

## 11) Markdown 인코딩

저장소 모든 `*.md`는 **UTF-8 with BOM**. Windows PowerShell이 BOM 없는 UTF-8을 CP949로 오인해 한글 깨짐 방지.

## 12) 미해결 항목 (작업 진입 전 사용자 confirm 필요)

- **렌더 파이프라인** — Built-in 유지 vs URP 전환 (3D 오픈월드 라이팅 고려 시 URP가 유리할 수 있음)
- **Input System** — 기본 InputManager 유지 vs 신규 Input System 패키지 (리바인딩 UI 필요 시 신규 권장)
- **저장 포맷** — JSON / Binary / PlayerPrefs(소량만) 중 선택
- **로컬라이제이션** — 한국어 단일 vs 다국어 (Unity Localization 패키지)
- **네트워크** — 싱글 전용 가정. 멀티 검토 시 별도 confirm
- **에셋 파이프라인** — 모델/모션/사운드 임포트 워크플로우, FBX 단위, 텍스처 압축 설정
- **Addressables** — 도입 여부 (오픈월드 메모리 관리 필요 시)
- **빌드/CI** — 미정

위 항목이 정해지면 §1, §6, §7에 반영.
