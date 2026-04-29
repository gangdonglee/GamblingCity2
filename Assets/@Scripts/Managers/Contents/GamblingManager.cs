using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 도박 세션의 진입점. 포커/블랙잭 게임 상태기를 보유하고 결과를 GameManager로 반영.
/// 의심도 관리(쫓겨남/입장 제한)도 여기서 트리거.
/// </summary>
public class GamblingManager
{
    public IGamblingGame CurrentGame { get; private set; }
    public EVenueType CurrentVenue { get; private set; }
    public EGamblingDifficulty CurrentDifficulty { get; private set; }

    Dictionary<int /*venueId*/, float /*banUntilTime*/> _venueBanUntil = new Dictionary<int, float>();

    public void StartGame(IGamblingGame game, EVenueType venue, EGamblingDifficulty diff)
    {
        if (CurrentGame != null) EndGame();
        CurrentGame = game;
        CurrentVenue = venue;
        CurrentDifficulty = diff;
        CurrentGame.OnEnter();
        Managers.Event.Raise(EEventType.GamblingStateChanged);
    }

    public void EndGame()
    {
        if (CurrentGame == null) return;
        CurrentGame.OnExit();
        CurrentGame = null;
        CurrentVenue = EVenueType.None;
        Managers.Game.Suspicion = 0; // 도박장 떠나면 의심도 초기화
        Managers.Event.Raise(EEventType.GamblingStateChanged);
    }

    public void Update()
    {
        CurrentGame?.OnUpdate();
    }

    /// <summary>의심도 초과 → 돈 몰수 + 추방 + 10분 입장 제한.</summary>
    public void HandleSuspicionExceeded()
    {
        // 차량/집 금고 외 보유 자금 몰수
        Managers.Game.Money = 0;
        // TODO: 차량/집 금고 자금은 SaveManager 또는 별도 wallet 분리해 보존
        EndGame();
        Managers.UI.ShowToast("도박장에서 쫓겨났습니다", EUIToastColor.Red);
    }

    public bool CanEnterVenue(int venueId)
    {
        if (_venueBanUntil.TryGetValue(venueId, out float until) == false) return true;
        return Time.unscaledTime >= until;
    }

    public void Clear()
    {
        EndGame();
    }
}

public interface IGamblingGame
{
    void OnEnter();
    void OnUpdate();
    void OnExit();
    EGamblingState State { get; }
}
