# 도박도시 (Unity) 개발 계획

[기획서/도박도시_Unity_기획서.md](기획서/도박도시_Unity_기획서.md) 기준 단계별 로드맵.
[Docs/Framework.md](Docs/Framework.md) §11 TODO 리스트를 Phase로 묶음.

각 Phase는 **검증 가능한 산출물**로 끝남. 매 세션 시작 시 "지금 어느 Phase인지" 먼저 식별.

## 핵심 전략: Vertical Slice First

기획서 규모는 크지만 **도박이 안 돌면 게임 자체가 의미 없다**. 따라서:

1. **3D/오픈월드는 뒤로 미룬다** — 빈 씬 + UI로 포커 한판부터 끝까지 동작.
2. **순서:** 도박 한 판 끝까지 → 스킬 효과 실제 적용 + 친밀도 트리거 → 메타 시스템 UI(집/차/마트) → 미션 → 마지막 3D 맵.

코어가 재미없으면 3D를 입혀도 재미없다. 코어가 재미있으면 3D 없이도 알파 테스트 가능.

---

## Phase 0 — 베이스 프레임워크 ✅ 완료

SlimeMaster/M2 레퍼런스 패턴 기반. **53개 C# 파일.** 상세는 [Docs/Framework.md](Docs/Framework.md).

**구축 완료:**
- Core 매니저 8종: `Data / Resource / Pool / Scene / Sound / UI / Save / Input`
- Contents 매니저 12종: `Game / Player / Economy / Inventory / Vehicle / NPC / Mission / Skill / Map / Gambling / Event / Coroutine`
- UI 베이스: `UI_Base` + `BindObjects/Buttons/Texts` enum 바인딩
- 도박 시스템: `PokerGame` / `BlackjackGame` / `PokerBettingTable` (기획서 §5.6 표)
- 스킬: `ETazzaSkill` + `Managers.Skill.GetDetectChance / RollDetect`
- 의심도: `MAX_SUSPICION` 도달 시 `HandleSuspicionExceeded` (몰수 + 추방)
- 세이브: `SaveManager` 슬롯 기반 JSON
- 입력: `EPlayerInputAction` 이벤트 발행

**빠진 것 (Phase 1+에서 해결):** 데이터 시트 로딩 실체, 카드 비주얼, 친밀도 트리거 호출 지점, 스킬 효과를 Deck/Hand에 적용하는 로직, 상호작용 UI 팝업, 메인 스토리.

---

## Phase 1 — 도박 한판 끝까지 동작 (예상 가장 무거움)

**목표:** 빈 씬에서 `UI_GamblingPopup` 띄우고 포커 1판을 시각·동작 완전체로 진행.

### 1-1. 데이터 시트 로딩 실체화
- `DataManager.Init` 안에 시트 7종 로드:
  - 도박꾼 / 마트 아이템 / 음식 / 차량 / 집 / 스킬 레벨 / 도박장 / 미션 풀
- **현재 베이스는 코드 상수/Dictionary 보유.** 시트 분량이 커지면 JSON으로 분리 + `@Resources/Data/`에 두고 `Managers.Resource.Load<TextAsset>` → `Newtonsoft.Json` 역직렬화
- DTO는 [@Scripts/Data/DataDefinitions.cs](Assets/@Scripts/Data/DataDefinitions.cs) 확장
- 변경/추가 시 `Define.cs` 매직넘버 금지

### 1-2. 카드 비주얼
- `UI_CardItem` SubItem 작성:
  - TMP 텍스트 표현 ("♠A", "♥10") — Phase 7에서 스프라이트 교체
  - 앞면/뒷면 토글, 강조 outline (현재 족보에 포함된 카드)
- 카드 셔플 애니메이션 (DOTween 또는 Coroutine 보간) — 수동 트리거 가능하게
- `UI_GamblingPopup` 안에서 4명 NPC + 플레이어 1명 좌석에 카드 그리기

### 1-3. 포커 룰 정밀화
- 현재 `PokerGame`은 진행 가능하지만 보강 필요:
  - **동률 처리:** 같은 족보 시 무늬 서열 비교 (♠ > ◆ > ♥ > ♣)
  - **A 처리:** 마운틴/백 스트레이트에서 A를 14 또는 1로 동적 평가
  - **베팅 라운드 제약:** 처음 2바퀴 전에는 더블/하프 가능, 2바퀴 뒤에는 콜/다이만 (기획서 §5.3)
- **EditMode 단위 테스트:**
  - 13족보 모든 케이스 + 무늬 동률
  - 4/5/6/7장 진행 시퀀스
  - `PokerBettingTable` lookup 모든 셀 검증

### 1-4. NPC 디시전 텀
- `Define.MIN_DECISION_TIME = 0.5f` 적용 (기획서 §3.11 #5)
- NPC 차례에서 `WaitForSeconds(MIN_DECISION_TIME)` 후 액션 발행
- "계산 중" 인디케이터 표시 (`UI_GamblingPopup`)

### 1-5. 디버그 토글 (PHASE_DEBUG 분기)
- F1: 의심도 0 (`Managers.Game.Suspicion = 0`)
- F2: 자금 +$10,000
- F3: 다음 딜 강제 패 입력
- F5: 라운드 재시작
- 빌드 분기에서 `#if UNITY_EDITOR || DEVELOPMENT_BUILD`로 차단

**완료 기준:**
- 빈 씬에서 `Managers.Gambling.StartGame(poker, ...)` → 5판 연속 무크래시
- 모든 EditMode 테스트 그린
- NPC 디시전 텀 0.5초 이상

**예상 LoC:** 1500~2000줄 (시트 데이터 제외). **소요:** 3~4주.

---

## Phase 2 — 스킬 효과 실제 적용 + 친밀도 트리거

**목표:** 마술사/관전자/설계자 스킬이 실제 Deck/Hand에 작용. 친밀도가 게임 종료 시 자동 변동.

### 2-1. 스킬 효과 적용 로직
- 현재 베이스는 `RollDetect` 들킴 판정만 있고 **실제 효과 미적용**.
- **마술사:** `MagicianEffect.Apply(deck, hand)` — 마킹 카드와 바꿔치기. 사용 횟수/유지 판은 `SkillManager`에서 카운트
- **관전자:** `ObserverEffect.Hide(card)` → 다음 판에서 `Restore` 가능. 지속 턴 종료 시 자동 트럼프 덱 반환
- **설계자:** `DesignerEffect.ArrangeNext(deck, target=playerSeats[i], hand=Hand_RoyalStraight)` — 딜러일 때 다음 딜에 특정 족보 패 배치
- 상호작용:
  - 관전자 사용 중 + 누군가 마술사 사용 → 숨긴 카드 자동 소실
  - 설계자 + 상대 관전자 사용 시 → 숨긴 패 정보 노출

### 2-2. 친밀도 트리거 호출
- `GamblingManager.OnRoundEnded(GambleResult)` 콜백에서 5종 성격별 ±10/±30 적용:
  - 측은함 / 과감함 / 매력적 / 신용자 / 사기꾼 (기획서 §7.3)
- `NPCManager.AdjustIntimacy(gamblerId, delta)` 한 곳에서만 변경
- 50↑ 팀 가능 알림, 20↓ 팀 자동 이탈
- **EditMode 테스트:** 각 성격 트리거 케이스 1개 이상

### 2-3. 의심도 흐름 정합성
- `RollDetect` true → `GameManager.AddSuspicion(1)` → MAX 도달 시 `GamblingManager.HandleSuspicionExceeded`
- 현재 베이스에 흐름은 있음. 실제 자금 몰수/10분 입장 불가 상태 유지(`DateTime.UtcNow` 기준) 검증
- 신용자 팀 결성 시 `MAX_SUSPICION` 2 → 3 적용 확인

**완료 기준:**
- 마술사 스킬 발동 → Hand에 마킹 카드 들어감 → 들키면 의심도 +1, 유지 횟수 끝나면 효과 종료
- 같은 시드로 100판 시뮬 시 친밀도 변동 안정적
- 신용자 팀 시 의심도 3까지 허용

**예상 LoC:** 800~1000줄. **소요:** 2주.

---

## Phase 3 — 메타 시스템 UI (도박장 밖)

**목표:** 도박장 밖에서 자본 운용. 데모 직전 단계.

### 3-1. 상호작용 팝업
- `UI_VehicleShopPopup` — 차량 구매/대여 (Vehicle 시트 기반)
- `UI_HouseSafePopup` — 집 금고 입출금
- `UI_MartShopPopup` — 마트 아이템 8종, 1개 착용 슬롯
- `UI_RestaurantPopup` — 음식 4종, 버프 중첩 불가 (덮어쓰기 모달)
- 각 팝업은 `UI_Popup` 상속 + enum 바인딩 패턴

### 3-2. 차량 시스템 마무리
- `VehicleController` 충돌 시 내구도 -10
- 0 이하 → 2초 후 폭발 (Coroutine)
- 폭발 시 2m 내 플레이어 50% 데미지 (`Physics.OverlapSphere`)
- 차량 폭발/스파크 VFX (ParticleSystem prefab) — placeholder OK
- 차량/집 금고 돈은 의심도 몰수 면제 (`HandleSuspicionExceeded`에서 분기)

### 3-3. 명성도/레벨 게이지 UI
- `UI_GameScene` HUD에 4단계 문양(♣♥◆♠) + 원형 게이지
- `Image.fillAmount` + `fillClockwise = false` (시계 반대)
- 레벨 게이지 동일 패턴

### 3-4. 블랙잭 룰 정합성
- `BlackjackGame.Hit/Stay` 동작 검증
- 딜러 16↓ 무조건 Hit / 17↑ Stay 자동
- A 처리 (11/1 동적), 스플릿, 블랙잭(2배 보상)

**완료 기준:** 집 구매 → 금고 보관 → 차량 구매 → 마트 아이템 착용 → 음식 버프 → 도박장 재입장 (의심도 영향 확인). 차량 폭발 데미지 동작.

**예상 LoC:** 1500~2000줄. **소요:** 3주.

---

## Phase 4 — 미션 시스템 (프롤로그까지)

**목표:** 삐삐 UI + 메인 스토리 프롤로그 + 서브 미션 자동 도착·만료.

### 4-1. 삐삐 UI 슬롯 인스턴싱
- `UI_PagerPopup`에 메시지 리스트 SubItem 인스턴싱 (현재 베이스에 슬롯 자리만 있음)
- 메인 = 노란색 / 서브 = 파랑색 분기
- 위/아래 2개씩 표시, 스크롤로 추가 메시지

### 4-2. 메인 스토리 (프롤로그 ~ Max 1차전)
- `StoryFlag` ScriptableObject + `StoryDirector` MonoBehaviour
- 프롤로그 5판 튜토리얼 → Max 패배 연출 → 스킬 1레벨씩 부여 → +$1,000 자본 → 자유 진행
- 컷씬은 Timeline 사용
- `IsMainStoryProgressing`인 동안 서브 미션 발급 중지 (베이스 이미 처리)

### 4-3. 서브 미션 자동 발급
- 5~10분 간격 (`Time.unscaledTime` 기준), 2분 후 만료 — `MissionManager` 베이스에 있음
- 평가별 배당금 4단계 (기획서 §4.4) 적용
- 수락 시 지도 노란 기둥 표시 (Phase 6에서 3D 마커, 지금은 미니맵 아이콘)
- 위치 진입 시 자동 도박 시작

### 4-4. 세이브 슬롯 스크린샷 캡처 헬퍼
- `ScreenCapture.CaptureScreenshotAsTexture()` 후 thumbnail PNG로 저장
- `SaveManager.Save(slot, data, screenshot)` 와이어업
- 침대 상호작용 시점에만 호출

**완료 기준:** 프롤로그 풀 플레이 가능 → 자유 진행 진입 → 서브 미션 1회 도착·수락·완료 → 세이브 후 재로드.

**예상 LoC:** 1000~1200줄. **소요:** 2주.

---

## ⭐ 데모 완성 지점 (Phase 0~4)

**~10주.** 3D 없이 UI 만으로 코어 루프 풀체크 가능.
데모 후 풀버전 진행 여부 재결정.

---

## Phase 5 — 3D 오픈월드 기반

**목표:** UI-only 모킹 → 실제 3D 맵 콜 구역 1개. **가장 무거운 Phase.**

- 지형: Unity Terrain
- 건물: ProBuilder placeholder → 후일 정식 모델 교체
- 캐릭터 + Mecanim Humanoid
  - 걷기/달리기/차량 탑승 — 30 FPS 키프레임 (기획서 §14.1)
- 카메라: Cinemachine 3인칭
- 길찾기: NavMesh (NPC 이동, 미션 마커)
- 미니맵: Render Texture + 카메라 회전형
- 진입 인터랙션: Trigger Collider + E 키 → 도박장 씬 Additive 로드
- 100m 바다 진입 사망 트리거
- **경찰 NPC 컨트롤러** (Framework.md §11 TODO 항목)

**자산 의존성 큼.** 외주/Mixamo/에셋 스토어 필요할 수 있음.

**완료 기준:** 콜 구역 1개에서 캐릭터로 자유 이동 → 도박장 진입 → Phase 1~4 기능 그대로 동작.

**예상 LoC:** 2000~3000줄. **소요:** 8~12주.

**진입 시점 confirm:**
- 자산 조달 (자체/외주/Mixamo)
- URP 전환 여부
- Addressables 적극 활용 시점

---

## Phase 6 — UI 정식화

- 메인 메뉴 / 환경설정 (AudioMixer 3그룹) / 세이브-로드 슬롯 그래픽
- 인게임 HUD 정식 그래픽
- 도박장 UI 정식 그래픽 — Phase 1 텍스트 카드 → 스프라이트 교체
- 차량 판매/구매 페이지, 스킬 트리, 조직 메뉴, 맵 메뉴 비주얼

**예상 LoC:** 1500~2000줄 + UI 에셋. **소요:** 3~4주.

---

## Phase 7 — 콘텐츠 확장 + 폴리시

- 메인 스토리 잔여분 (와투 의뢰 → Gram 추적 → 결말)
- **다중 구역**: 콜/하프/올인 분리 + 비행기/다리 차단 (`MapManager` 활용)
- **다국적 도박**: 중국 마작 / 미국 슬롯 / 한국 화투 / 일본 친치로 — 각각 `IGamblingGame` 구현
- **경찰 매수** 시스템 + 구역별 소지금 제약 (`EconomyManager` 활용)
- 사운드/BGM/SFX (AudioMixer + AudioSource pool)
- 밸런싱 (베팅 확률표·가격·친밀도 변동치)

**예상 소요:** 8주+.

---

## 일정 추정 (1인 풀타임 기준)

| Phase | 내용 | 예상 |
|---|---|---|
| 0 | 베이스 프레임워크 | ✅ 완료 |
| 1 | 도박 한판 끝까지 + 시트 + 카드 비주얼 | 3~4주 |
| 2 | 스킬 효과 적용 + 친밀도 트리거 | 2주 |
| 3 | 메타 시스템 UI | 3주 |
| 4 | 미션 + 프롤로그 | 2주 |
| **— 데모 완성 —** | **Phase 0~4** | **~10주** |
| 5 | 3D 오픈월드 | 8~12주 (자산 외주 시 단축) |
| 6 | UI 정식화 | 3~4주 |
| 7 | 콘텐츠 + 폴리시 | 8주+ |
| **풀버전 합계** | | **~30~40주** (자산 제외) |

3D 자산(맵/캐릭터/차량 모델) 자체 제작 시 +20~40주.

---

## 확정 결정값

1. **타겟 분량:** 데모(Phase 0~4)까지 — 약 10주. 데모 완성 후 풀버전 여부 재결정.
2. **블랙잭:** 베이스에 이미 `BlackjackGame` 존재 → Phase 3에서 룰 정합성 검증.
3. **카드 표시:** 텍스트 ("♠A", "♥10") — Phase 6에서 스프라이트 교체.
4. **저장 포맷:** JSON (`Newtonsoft.Json` 또는 `JsonUtility`) + 침대 상호작용에서만 호출.
5. **디버그 토글:** F1~F5, `#if UNITY_EDITOR || DEVELOPMENT_BUILD` 분기.
6. **친밀도:** 영구 (시간 감쇠 없음).
7. **데이터 단일 출처:**
   - 작은 표는 코드 상수/Dictionary (현재 `PokerBettingTable` 방식)
   - 큰 시트는 JSON + `Managers.Resource.Load<TextAsset>` → `DataManager` Dictionary
   - **ScriptableObject 도입은 별도 confirm** (현재 베이스는 사용 안 함)
8. **렌더 파이프라인:** Built-in 유지. Phase 5에서 URP 전환 재검토.
9. **Input System:** 기본 InputManager 유지. Phase 6 리바인딩 UI 필요 시 신규로 전환 검토.
10. **asmdef:** 미도입. Phase 5 진입 시 컴파일 시간 보고 결정.

---

## 진입 전 confirm 필요 (Phase별)

- **Phase 1:**
  - 기획서 §17-1 (7장/높은 판돈 페어·노 메이드 하프 분기 표 깨짐) — 49/50/0.5/0.5 가정 OK?
  - 시트 형식 — 코드 상수 유지 vs JSON 분리 (전체 7~8개 시트 일관성)
- **Phase 2:**
  - §17-2 (도박꾼 분포 5명 vs 4명 모순)
  - §17-12 (친밀도 초기값)
  - §17-11 (팀 사인 입력 키)
- **Phase 3:**
  - §17-8 (차량 폭발 2m 정확히 구체 트리거?)
  - §17-9 (명성도/레벨 상승 룰)
- **Phase 4:**
  - §17-10 (미션 평가 변동치)
- **Phase 5:** 자산 조달, URP, Addressables, asmdef
- **Phase 7:** 다국적 도박 룰 상세 (마작/슬롯/화투/친치로)

---

## Phase 진행 시 작업 절차

1. **이 문서에서 현재 Phase 식별** → 해당 Phase의 sub-section을 작업 단위로 분해
2. **진입 전 confirm 항목** 확인 → 사용자에게 옵션 제시
3. **작업 분해 → TodoWrite로 추적**
4. 각 작업:
   - 기획서 해당 §재확인
   - 베이스 매니저/UI 컨벤션 준수 ([CLAUDE.md](CLAUDE.md), [Docs/CodeStyle.md](Docs/CodeStyle.md))
   - EditMode 테스트 가능한 범위는 테스트 작성
   - 사용자 검증
5. **Phase 완료 시** 본 문서 해당 Phase에 ✅ 표시 + 다음 Phase confirm 항목 리뷰
