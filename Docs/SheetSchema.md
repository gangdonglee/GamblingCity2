# 시트 스키마 (Design.xlsx)

> 디자이너용 시트 편집 가이드. 본 문서는 [@Scripts/Data/DataDefinitions.cs](../Assets/@Scripts/Data/DataDefinitions.cs) DTO와 1:1 매핑.

## 워크플로우

```
1. Sheets/Design.xlsx 편집 (디자이너)
2. Unity 에디터 메뉴: Tools > Sheets > Import All
3. 자동 변환:
   - Sheets/Design.xlsx → Assets/@Resources/Data/{탭이름}.json
   - "Data" Addressables 그룹에 자동 등록 (key = 탭 이름)
4. 게임 실행 시 DataManager.Init()이 JSON을 Dictionary로 로드
```

- **시트 위치:** `Sheets/Design.xlsx` (프로젝트 루트, Assets 밖)
- **시트 탭 이름** = JSON 파일명 = Addressables 키 (예: `Item`, `Food`, `Gambler`, ...)
- **첫 row** = 컬럼명 (DTO 필드명과 정확히 일치, 대소문자 구분)
- **두 번째 row부터** = 실제 데이터
- **빈 row** (첫 컬럼 비어있음) = 자동 skip

## 공통 규칙

- **enum 컬럼**은 enum 멤버 이름 그대로 (예: `Pitiful`, `Bold`). 한국어 X. 대소문자 무관(ignoreCase).
- **빈 셀**은 해당 필드를 default 값으로 둠.
- 숫자는 자동 변환 (Excel이 셀 형식을 "숫자"로 두면 OK).
- 한글 문자열도 그대로 사용 가능 (UTF-8 BOM 없음).

---

## 시트 탭별 컬럼 명세

### `Item` 탭 ([ItemData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| ItemId | int | 10001~10007 권장 (Define.cs와 일치) |
| Name | string | 예: "반짝거리는 은반지" |
| IconKey | string | Addressables 키 (현재 빈 값 가능) |
| Type | EItemType | `Equipment` / `Consumable` / `Etc` |
| Price | int | 달러 |
| MaxUses | int | 0 = 무제한 |
| EffectDescription | string | 인게임 표시용 텍스트 |

**기획서 §11.4 참조 데이터:**

| ItemId | Name | Type | Price | MaxUses |
|---|---|---|---|---|
| 10001 | 반짝거리는 은반지 | Equipment | 200 | 0 |
| 10002 | 거울 같은 금반지 | Equipment | 300 | 0 |
| 10003 | 반짝 거리는 라이터 | Consumable | 200 | 2 |
| 10004 | 카드 주머니 | Equipment | 2000 | 0 |
| 10005 | 수상한 장갑 | Equipment | 2000 | 0 |
| 10006 | 관심 인형 | Consumable | 5000 | 2 |
| 10007 | 독신주의자의 반지 | Equipment | 20000 | 5 |

---

### `Food` 탭 ([FoodData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| FoodId | int | |
| Name | string | |
| Type | EFoodType | `HotDog` / `Hamburger` / `Steak` / `TurkeyRoast` |
| Price | int | |
| EffectDescription | string | |

**기획서 §11.3:**

| FoodId | Name | Type | Price |
|---|---|---|---|
| 1 | 핫도그 | HotDog | 5 |
| 2 | 햄버거 | Hamburger | 10 |
| 3 | 스테이크 | Steak | 50 |
| 4 | 칠면조 구이 | TurkeyRoast | 1000 |

---

### `Gambler` 탭 ([GamblerData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| GamblerId | int | |
| Name | string | |
| PortraitKey | string | Addressables 키 (현재 빈 값 가능) |
| Personality | EGamblerPersonality | `Pitiful` / `Bold` / `Charming` / `Trusting` / `Trickster` |
| Level | int | 1~3 |
| SkillPoints | int | Level×3 (1→3, 2→6, 3→9) |

**기획서 §7:** 구역당 5명, 도박꾼 레벨 1~3.

---

### `Mission` 탭 ([MissionData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| MissionId | int | |
| Type | EMissionType | `Main` / `Sub` / `Tutorial` |
| SenderName | string | |
| ContentText | string | 메시지 내용 |
| RequiredEvaluation | int | 평가 컷오프 (이 값 ≤ 평가 시 도착) |
| RewardMin | long | 배당금 하한 |
| RewardMax | long | 배당금 상한 |
| ProfitMinRate | float | 0.05 = 5% |
| ProfitMaxRate | float | |
| TargetVenue | EVenueType | 미션 장소 |

**기획서 §4.4 평가별 배당:**

| RequiredEvaluation | RewardMin~Max | Profit |
|---|---|---|
| 0 | 10000 ~ 15000 | 0.05 ~ 0.10 |
| 100 | 30000 ~ 50000 | 0.10 ~ 0.15 |
| 200 | 100000 ~ 500000 | 0.15 ~ 0.20 |
| 300 | 1000000 ~ 1500000 | 0.15 ~ 0.20 |

---

### `Vehicle` 탭 ([VehicleData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| VehicleId | int | |
| Name | string | |
| ModelKey | string | Addressables 키 |
| Price | int | 대여가는 자동으로 Price/10 |
| Durability | int | 기본 300 (Define.DEFAULT_VEHICLE_DURABILITY) |

---

### `House` 탭 ([HouseData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| HouseId | int | |
| Name | string | |
| Grade | EHouseGrade | `Poor` / `Mid` / `Rich` |
| Price | int | |
| GarageMaxSlots | int | |
| SafeMaxMoney | long | 금고 한도 |
| Zone | EZoneType | `Call` / `Half` / `AllIn` |

**기획서 §11.1:**

| Grade | Price | Garage | Safe | Zone |
|---|---|---|---|---|
| Poor | 3000 | 1 | 3000 | Call |
| Mid | 50000 | 3 | 50000 | Half |
| Rich | 1000000 | 5 | 1000000 | AllIn |

---

### `Skill` 탭 ([SkillData](../Assets/@Scripts/Data/DataDefinitions.cs))

레벨별 1 row. 한 스킬당 5 row 정도.

| 컬럼 | 타입 | 비고 |
|---|---|---|
| SkillId | int | |
| Skill | ETazzaSkill | `Designer` / `Observer` / `Magician` |
| Level | int | 1~5 |
| Name | string | 트리 명칭 (예: "조잡한 문양의 카드") |
| Description | string | |
| DetectChance | float | 0.20 / 0.10 / 0.30 (Define 상수와 동일) |
| MaxUses | int | 마술사: 1/2/3/4 등 |
| DurationTurn | int | 관전자: 1/2/3/5/-1(무한) |
| CooldownTurn | int | 관전자 재사용 대기 |

**기획서 §6.1~6.3 표 그대로.**

---

### `Venue` 탭 ([GamblingVenueData](../Assets/@Scripts/Data/DataDefinitions.cs))

| 컬럼 | 타입 | 비고 |
|---|---|---|
| VenueId | int | |
| Name | string | |
| VenueType | EVenueType | `Gambling` / `FreeGambling` / `Casino` |
| Difficulty | EGamblingDifficulty | `Easy` / `Normal` / `Hard` / `Free` |
| Zone | EZoneType | `Call` / `Half` / `AllIn` |
| MinEntryMoney | int | Easy=1000, Normal=10000, Hard=100000 (Define 상수) |

---

## enum 값 빠른 참조

| enum | 값 |
|---|---|
| EItemType | None / Equipment / Consumable / Etc |
| EFoodType | None / HotDog / Hamburger / Steak / TurkeyRoast |
| EGamblerPersonality | None / Pitiful / Bold / Charming / Trusting / Trickster |
| EMissionType | None / Main / Sub / Tutorial |
| EVenueType | None / Casino / Gambling / FreeGambling / Mart / Restaurant / ClothShop / House |
| EGamblingDifficulty | None / Easy / Normal / Hard / Free |
| EHouseGrade | None / Poor / Mid / Rich |
| EZoneType | None / Call / Half / AllIn |
| ETazzaSkill | None / Designer / Observer / Magician |

전체 enum은 [Define.cs](../Assets/@Scripts/Utils/Define.cs) 참조.

---

## 트러블슈팅

| 증상 | 원인 / 해결 |
|---|---|
| `tab '{name}' not found` | 시트 탭 이름이 정확하지 않음. 대소문자 확인 |
| `parse failed: ...` | enum 값 오타 또는 한국어 입력. 영어 멤버 이름만 OK |
| Import 후 Play해도 Dictionary 비어있음 | Addressables Play Mode가 `Use Asset Database`인지 확인 |
| `Sheets/Design.xlsx not found` | 프로젝트 루트(`E:\GamblingCity2\Sheets\Design.xlsx`)에 파일 있는지 확인 |
| 한글 깨짐 | 시트는 UTF-8 인코딩 자동, 셀 형식이 "텍스트"인지 확인 |
