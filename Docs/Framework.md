# 도박도시 (GamblingCity2) 프레임워크 가이드

> 기획서 *"도박도시"* 의 시스템(3D 오픈월드 + 사행성 도박)을 레퍼런스(SlimeMaster, M2) 패턴으로 구현한 베이스 프레임워크 사용 설명서.

## 1. 진입점

```text
씬 → BaseScene.Init() → Managers.Init()
        ↓
Managers.UI.ShowSceneUI<UI_TitleScene>()  // TitleScene
Managers.UI.ShowSceneUI<UI_GameScene>()   // GameScene
```

씬 이동은 항상 `Managers.Scene.LoadScene(EScene.GameScene)` 으로 한다.

## 2. 매니저 책임 분리

| 분류 | 매니저 | 책임 |
|------|--------|------|
| Core | DataManager | 시트(아이템/도박꾼/미션/차량/집/스킬/도박장) 로드 후 Dictionary로 노출 |
| Core | ResourceManager | Addressables/Resources 로드 + 풀링 위임 |
| Core | PoolManager | 프리팹 풀 |
| Core | SceneManagerEx | 씬 전환 + `CurrentScene` 추적 |
| Core | SoundManager | BGM/SubBGM/Effect 3채널 + 볼륨 |
| Core | UIManager | Scene/Popup/Toast 스택, 팝업 시 자동 timeScale 0 |
| Core | SaveManager | 슬롯 기반 JSON 세이브 (집 침대에서만) |
| Core | InputManager | 기획서 키바인딩 → `EPlayerInputAction` 이벤트 |
| Contents | GameManager | 영구 데이터(돈/명성도/레벨/의심도)와 게임오버 트리거 |
| Contents | PlayerManager | 세션 한정(Hp/현재 차량/현재 건물) |
| Contents | EconomyManager | 구역별 보유 한도, 경찰 매수, 차량 구매/렌트 |
| Contents | InventoryManager | 마트 아이템 인벤토리 + 1개 착용/사용횟수 |
| Contents | VehicleManager | 차고/렌트/내구도/금고 |
| Contents | NPCManager | 도박꾼 친밀도, 팀 결성/이탈 |
| Contents | MissionManager | 메인/서브 미션 인박스, 5~10분 간격 자동 발급 |
| Contents | SkillManager | 설계자/관전자/마술사 스킬 학습/들킬 확률 |
| Contents | MapManager | 구역 잠금/해금, 미니맵 마커 |
| Contents | GamblingManager | 포커/블랙잭 세션 진입점, 의심도 추방 처리 |
| Contents | EventManager | 약결합 이벤트 버스 (`EEventType`) |

## 3. 도박 시스템 흐름

```csharp
// 포커 세션 진입
var seats = new List<PokerSeat>
{
    new PokerSeat { IsHumanPlayer = true, Money = Managers.Game.Money, MinCall = 100 },
    new PokerSeat { GamblerId = 1001, Money = 100_000, MinCall = 100 },
};
var poker = new PokerGame();
poker.Setup(seats);
Managers.Gambling.StartGame(poker, EVenueType.Gambling, EGamblingDifficulty.Normal);

// 플레이어 입력 → UI_GamblingPopup → poker.SubmitPlayerAction(EBettingAction.Call)
```

`PokerBettingTable` 이 기획서 NPC 베팅 확률표(받은 카드 수 × 판돈 수준 × 족보 카테고리)를 그대로 구현. NPC 차례에서 자동 호출.

블랙잭은 `BlackjackGame.Hit()` / `Stay()` 호출. 딜러 16↓ 무조건 힛, 17↑ 스테이.

## 4. 스킬 시스템

세 종류: `ETazzaSkill.Designer / Observer / Magician`. 들킬 확률은 `Managers.Skill.GetDetectChance(skill)` 한 곳에서 계산 (음식/장착 아이템 보정 포함). 발동 시 `RollDetect(skill)` 호출 → true면 의심도 +1.

`Managers.Game.Suspicion` 가 `MAX_SUSPICION` 도달 시 `GamblingManager.HandleSuspicionExceeded()` → 자금 몰수 + 추방.

## 5. 미션 시스템

- 메인 미션: `IsMainStoryProgressing == true` 인 동안 서브 미션 발급 중지.
- 서브 미션: 실시간 5~10분 간격 자동 생성, 2분 후 만료.
- UI: `UI_PagerPopup` (T 키)에서 메시지 확인 → 수락 시 `MissionManager.TryAccept(id)`.

## 6. UI 패턴 (UI_Base + enum 바인딩)

```csharp
public class UI_FooPopup : UI_Popup
{
    enum GameObjects { ContentObject }
    enum Buttons     { CloseButton }
    enum Texts       { TitleText }

    public override bool Init()
    {
        if (base.Init() == false) return false;
        BindObjects(typeof(GameObjects));
        BindButtons(typeof(Buttons));
        BindTexts(typeof(Texts));

        GetButton((int)Buttons.CloseButton).gameObject.BindEvent(_ => ClosePopupUI());
        return true;
    }
}
```

프리팹의 GameObject 이름을 enum 멤버 이름과 정확히 일치시키면 자동 바인딩.

## 7. 입력 매핑 (기획서 PC 조작키)

| 키 | 액션 |
|----|------|
| WASD | 이동 (도박 중엔 패 보기) |
| Shift | 뛰기 토글 |
| E | 상호작용 |
| F | 차량 탑승/하차 |
| 1/2/3/4 | 콜/하프/다이/올인 (도박 중) |
| Tab | 스킬 탭 |
| T | 삐삐 |
| M | 맵 |
| K | 스킬 페이지 |
| ESC | 메뉴 |

InputManager가 `EPlayerInputAction` 이벤트로 일괄 발행.

## 8. 세이브 시스템

- 위치: `%appdata%/.../Saves/save_{n}.json` + `save_{n}.png`
- 제약(기획서): "집에서 잘 때만" 저장 → SaveManager.Save 호출 직전에 침대 상호작용 체크.

```csharp
SaveData data = Managers.Game.CreateSaveData("AutoSave");
Managers.Save.Save(slotIndex: 0, data, screenshot);
```

## 9. 게임 데이터(GameData) 핵심 필드

- `Money / Fame / PlayerLevel / Exp / SkillPoints / Suspicion / Evaluation`
- `HouseGrade / HouseSafeMoney` — 집 금고는 몰수 안 됨
- `OwnedVehicles[]` — `OwnedVehicle.SafeMoney` 도 몰수 면제
- `Gamblers[]` — 친밀도/스킬 트리
- `ActiveFoodBuff` — 음식 효과 1개만 적용 (중첩 불가)

## 10. 신규 추가 가이드

| 추가하는 것 | 위치 |
|-------------|------|
| 새 enum/상수 | `Utils/Define.cs` |
| 새 매니저 | `Managers/Contents/` 또는 `Core/` + `Managers.cs` 등록 |
| 새 팝업 | `UI/Popup/UI_XxxPopup.cs` (UI_Popup 상속) |
| 새 도박 룰 | `Contents/Gambling/` (`IGamblingGame` 구현) |
| 새 카드 평가 | `Contents/Card/` |
| 새 NPC 종류 | `Controllers/Creature/` (CreatureController 상속) |
| 시트 데이터 | `Data/DataDefinitions.cs` 에 DTO 추가 → DataManager.Init 에서 로드 |

## 11. 미구현 (TODO)

다음은 본 베이스에 들어가지 않은 항목으로, 기능 구현 시 채워야 한다.

- 데이터 시트 로딩 실체 (`DataManager.Init`)
- UI_PagerPopup / UI_LoadGamePopup 의 SubItem 슬롯 인스턴싱
- 카드 비주얼 (`UI_CardItem` SubItem) 및 카드 셔플 애니메이션
- 포커: 같은 족보 시 무늬 서열 비교 / A를 14로 처리하는 케이스 정밀화
- 도박꾼 AI 디시전 텀(`Define.MIN_DECISION_TIME` 적용)
- 경찰 NPC 컨트롤러
- 차량 폭발/스파크 VFX
- 친밀도 변화 트리거(다이 연속, 스킬 사용 등)는 GamblingManager 종료 콜백에서 호출 필요
- 세이브 슬롯 스크린샷 캡처 헬퍼
- 마술사/관전자 스킬 발동 → Deck/Hand 에 적용하는 로직
- 음식점/마트/집 상호작용 UI(`UI_VehicleShopPopup`, `UI_HouseSafePopup` 등)
