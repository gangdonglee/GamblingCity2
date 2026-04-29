using System.Collections.Generic;
using UnityEngine;

public class Define
{
    #region 기본 상수
    public const int MAX_PLAYER_LEVEL = 10;
    public const int MAX_TEAMMATE_COUNT = 1;          // 팀원(도박꾼) 최대 1명
    public const int MAX_GAMBLER_PER_ZONE = 5;        // 구역당 도박꾼 NPC 수
    public const int MAX_FRIENDSHIP = 100;            // 친밀도 최대치
    public const int FRIENDSHIP_TEAM_THRESHOLD = 50;  // 팀 결성 가능 기준
    public const int FRIENDSHIP_LEAVE_THRESHOLD = 20; // 팀 이탈 기준
    public const int DEFAULT_PLAYER_HP = 100;
    public const int DEFAULT_VEHICLE_DURABILITY = 300;
    public const int VEHICLE_HIT_DAMAGE = 10;
    public const float VEHICLE_EXPLOSION_RANGE = 2f;  // 폭발 데미지 범위 (m)
    public const float VEHICLE_EXPLOSION_DELAY = 2f;
    public const float DROWN_DEPTH = 100f;            // 100m 이상 떨어지면 사망 처리
    #endregion

    #region 도박장 / 의심도
    public const int MAX_SUSPICION = 3;               // 의심도 최대치
    public const int SUSPICION_BAN_DURATION_SEC = 600; // 쫓겨난 후 입장 불가 시간 (10분)
    public const float MIN_DECISION_TIME = 0.5f;      // NPC 베팅 결정 최소 대기 시간

    // 도박장 최소 소지금
    public const int MIN_MONEY_LOW   = 1_000;
    public const int MIN_MONEY_MID   = 10_000;
    public const int MIN_MONEY_HIGH  = 100_000;

    // 구역별 최대 보유 가능 금액
    public const int ZONE_LIMIT_CALL = 50_000;
    public const int ZONE_LIMIT_HALF = 500_000;
    // 올인 구역은 무제한
    #endregion

    #region 서브 미션
    public const float SUBMISSION_INTERVAL_MIN_SEC = 300f;  // 5분
    public const float SUBMISSION_INTERVAL_MAX_SEC = 600f;  // 10분
    public const float SUBMISSION_TIMEOUT_SEC = 120f;       // 2분 후 자동 삭제
    #endregion

    #region 스킬 들킬 확률
    public const float SKILL_DETECT_DESIGNER  = 0.20f; // 설계자
    public const float SKILL_DETECT_OBSERVER  = 0.10f; // 관전자
    public const float SKILL_DETECT_MAGICIAN  = 0.30f; // 마술사
    #endregion

    #region 명성도
    public const int FAME_CLUB_MAX     = 99;
    public const int FAME_HEART_MAX    = 199;
    public const int FAME_DIAMOND_MAX  = 299;
    public const int FAME_SPADE_BASE   = 300; // 300이상 ♠
    public const int FAME_SPADE_CAP    = 399; // 399 이상이면 게이지 99 유지
    #endregion

    #region 카드
    public const int CARD_PER_DECK = 52;
    public const int POKER_INITIAL_DEAL_COUNT = 4;
    public const int POKER_MAX_HAND_COUNT = 7;
    public const int BLACKJACK_TARGET = 21;
    public const int BLACKJACK_DEALER_HIT_LIMIT = 16;
    #endregion

    #region 데이터 ID (예시 / 확장 시 본 영역에 추가)
    public const int ITEM_ID_SILVER_RING       = 10001;
    public const int ITEM_ID_GOLD_RING         = 10002;
    public const int ITEM_ID_SHINY_LIGHTER     = 10003;
    public const int ITEM_ID_CARD_POUCH        = 10004;
    public const int ITEM_ID_SUSPICIOUS_GLOVES = 10005;
    public const int ITEM_ID_ATTENTION_DOLL    = 10006;
    public const int ITEM_ID_LONELY_RING       = 10007;
    #endregion

    #region Enum

    public enum EScene
    {
        Unknown,
        TitleScene,
        LoadingScene,
        GameScene,
    }

    public enum ESound
    {
        Bgm,
        SubBgm,
        Effect,
        Max,
    }

    public enum ELanguage
    {
        Korean,
        English,
    }

    public enum ETouchEvent
    {
        Click,
        Pressed,
        PointerDown,
        PointerUp,
        BeginDrag,
        Drag,
        EndDrag,
        LongPressed,
        Enter,
    }

    public enum EEventType
    {
        None,
        MoneyChanged,
        FameChanged,
        ExpChanged,
        LevelChanged,
        SkillPointChanged,
        SuspicionChanged,
        InventoryChanged,
        TeamChanged,
        PagerMessageReceived,
        SubMissionAccepted,
        SubMissionCompleted,
        GamblingStateChanged,
        SaveLoaded,
        VehicleDestroyed,
    }

    public enum EObjectType
    {
        None,
        Player,
        Gambler,    // 동료/적 도박꾼 NPC
        Dealer,
        Civilian,
        Police,
        Vehicle,
        Item,
    }

    // 도박장 / 구역 등급
    public enum EZoneType
    {
        None,
        Call,    // 콜 구역 (쉬움)
        Half,    // 하프 구역 (보통)
        AllIn,   // 올인 구역 (어려움)
    }

    public enum EVenueType
    {
        None,
        Casino,           // 카지노
        Gambling,         // 일반 도박장
        FreeGambling,     // 프리 도박장 (서브 미션 전용)
        Mart,
        Restaurant,
        ClothShop,
        House,            // 집
    }

    public enum EGamblingDifficulty
    {
        None,
        Easy,    // 낮음
        Normal,  // 보통
        Hard,    // 높음
        Free,    // 프리 (서브 미션)
    }

    public enum EHouseGrade
    {
        None,
        Poor,    // 빈부
        Mid,     // 중상
        Rich,    // 부유
    }

    // 명성도 등급 (♣ ♥ ◆ ♠)
    public enum EFameGrade
    {
        Club,
        Heart,
        Diamond,
        Spade,
    }

    // 카드 무늬 (스페이드, 다이아, 하트, 클로버 - 기획서 정의 서열 그대로)
    public enum ECardSuit
    {
        Spade,
        Diamond,
        Heart,
        Club,
    }

    public enum ECardRank
    {
        Ace = 1,
        Two, Three, Four, Five, Six, Seven, Eight, Nine, Ten,
        Jack = 11,
        Queen = 12,
        King = 13,
    }

    // 포커 족보
    public enum EPokerHand
    {
        None = 0,
        Top,                    // 13 탑
        OnePair,                // 12
        TwoPair,                // 11
        Triple,                 // 10
        Straight,               // 9
        BackStraight,           // 8 백스트레이트
        Mountain,               // 7 마운틴
        Flush,                  // 6
        FullHouse,              // 5
        FourCard,               // 4 포카드
        StraightFlush,          // 3
        BackStraightFlush,      // 2 백스트레이트 플러쉬
        RoyalStraightFlush,     // 1 로얄
    }

    public enum EPokerHandCategory
    {
        NoMade,
        Pair,
        MadeLow,
        MadeHigh,
        RoyalMade,
    }

    public enum EBettingAction
    {
        None,
        Call,    // 콜 (삥)
        Half,    // 하프
        AllIn,   // 올인
        Die,     // 다이
        Check,   // 체크
        Double,  // 더블
    }

    public enum EBlackjackAction
    {
        None,
        Hit,
        Stay,
        Split,
        Bust,
    }

    public enum ETazzaSkill
    {
        None,
        Designer,    // 설계자
        Observer,    // 관전자
        Magician,    // 마술사
    }

    // 도박꾼(NPC) 성격
    public enum EGamblerPersonality
    {
        None,
        Pitiful,     // 측은함
        Bold,        // 과감함
        Charming,    // 매력적
        Trusting,    // 신용자
        Trickster,   // 사기꾼
    }

    public enum EItemType
    {
        None,
        Equipment,   // 장비 (반지/장갑 등)
        Consumable,  // 소모품 (음식, 라이터 등)
        Etc,
    }

    public enum EFoodType
    {
        None,
        HotDog,        // 핫도그 - 들킬 확률 1.2배 감소
        Hamburger,     // 햄버거 - 들킬 확률 1.3배 감소
        Steak,         // 스테이크 - 친밀도 상승 1.5배
        TurkeyRoast,   // 칠면조 구이 - 친밀도 상승 2.5배
    }

    public enum EVehicleState
    {
        Idle,
        Owned,
        Rented,
        Destroyed,
    }

    public enum EMissionType
    {
        None,
        Main,    // 메인 스토리 (노란색)
        Sub,     // 서브 미션 (푸른색)
        Tutorial,
    }

    public enum EMissionState
    {
        None,
        Pending,    // 메시지 도착, 미수락
        Accepted,
        InProgress,
        Completed,
        Failed,
        Expired,
    }

    public enum EGamblingState
    {
        None,
        WaitingPlayers,
        Dealing,
        Betting,
        DiscardOpen,
        Showdown,
        Settle,
        Closed,
    }

    public enum EUIToastColor
    {
        Black,
        Red,
        Yellow,
        Blue,
        Green,
    }

    public enum EPlayerInputAction
    {
        MoveForward,
        MoveBack,
        MoveLeft,
        MoveRight,
        Sprint,
        Interact,
        VehicleEnterExit,
        ExitGambling,
        BetCall,
        BetHalf,
        BetDie,
        BetAllIn,
        OpenSkillTab,
        OpenPager,
        OpenMap,
        OpenSkillPage,
        OpenMenu,
    }

    #endregion
}

public static class FameUIColors
{
    public static readonly Color Club    = new Color(0.65f, 0.65f, 0.65f);
    public static readonly Color Heart   = new Color(1f, 0.35f, 0.35f);
    public static readonly Color Diamond = new Color(0.35f, 0.65f, 1f);
    public static readonly Color Spade   = new Color(1f, 0.85f, 0.2f);
}
