using System.Collections.Generic;
using UnityEngine;
using static Define;

public class TitleScene : BaseScene
{
    protected override void Init()
    {
        base.Init();
        SceneType = EScene.TitleScene;
        Managers.UI.ShowSceneUI<UI_TitleScene>();
    }

    public override void Clear() { }

    // Phase 1-2 검증용 임시 진입점: G 키 → 더미 포커 게임 시작 (5좌석, 각 $100,000).
    // Phase 5+ 정식 메인 메뉴 추가 시 제거.
    void Update()
    {
        // G 또는 Space — 둘 다 진입 가능 (단일 키 미동작 시 디버깅용)
        if (Input.GetKeyDown(KeyCode.G) || Input.GetKeyDown(KeyCode.Space))
        {
            Debug.Log("[TitleScene] G/Space pressed");
            StartDummyPoker();
        }
    }

    void StartDummyPoker()
    {
        if (Managers.Gambling.CurrentGame != null)
        {
            Debug.Log("[TitleScene] poker already running");
            return;
        }

        Managers.Game.Money = 100_000;

        var seats = new List<PokerSeat>
        {
            new PokerSeat { IsHumanPlayer = true,  Money = 100_000, MinCall = 100 },
            new PokerSeat { GamblerId = 1001, Money = 100_000, MinCall = 100 },
            new PokerSeat { GamblerId = 1002, Money = 100_000, MinCall = 100 },
            new PokerSeat { GamblerId = 1003, Money = 100_000, MinCall = 100 },
            new PokerSeat { GamblerId = 1004, Money = 100_000, MinCall = 100 },
        };

        var poker = new PokerGame();
        poker.Setup(seats);
        Managers.Gambling.StartGame(poker, EVenueType.Gambling, EGamblingDifficulty.Normal);
        Managers.UI.ShowPopupUI<UI_GamblingPopup>();

        Debug.Log("[TitleScene] dummy poker started (5 seats, $100,000 each)");
    }
}
