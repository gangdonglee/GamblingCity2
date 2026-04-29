using UnityEngine;
using static Define;

/// <summary>
/// 도박도시 전역 상태(현재 씬, 영구 데이터, 명성도/레벨/돈 헬퍼).
/// 실제 영구 데이터는 GameData에, 매니저는 그 위에 오는 게이트웨이.
/// </summary>
public class GameManager
{
    public GameData Data { get; private set; } = new GameData();

    public bool IsInGameScene => Managers.Scene.CurrentScene is GameScene;

    public PlayerController Player { get; set; }

    public void Init()
    {
        // 새 게임 디폴트
        Data = new GameData();
    }

    public void LoadFromSave(SaveData save)
    {
        Data = save.GameData;
        Managers.Event.Raise(EEventType.SaveLoaded);
        Managers.Event.Raise(EEventType.MoneyChanged);
        Managers.Event.Raise(EEventType.FameChanged);
        Managers.Event.Raise(EEventType.LevelChanged);
    }

    public SaveData CreateSaveData(string saveName)
    {
        return new SaveData
        {
            SaveName = saveName,
            GameData = Data,
        };
    }

    #region Money
    public long Money
    {
        get => Data.Money;
        set
        {
            Data.Money = Mathf.Max(0, (int)value);
            Managers.Event.Raise(EEventType.MoneyChanged);
            CheckGameOver();
        }
    }

    public void AddMoney(long amount)
    {
        Money += amount;
    }

    public bool TrySpendMoney(long amount)
    {
        if (Money < amount) return false;
        Money -= amount;
        return true;
    }

    void CheckGameOver()
    {
        if (Data.Money <= 0)
        {
            // 기획서: 자본금 0 → 게임 오버 (마지막 저장 불러오기)
            Debug.Log("[GameManager] GameOver - money depleted");
            // TODO: 게임 오버 연출
        }
    }
    #endregion

    #region Fame
    public int Fame
    {
        get => Data.Fame;
        set
        {
            Data.Fame = Mathf.Clamp(value, 0, FAME_SPADE_CAP);
            Managers.Event.Raise(EEventType.FameChanged);
        }
    }

    public EFameGrade FameGrade => Util.GetFameGrade(Data.Fame);
    #endregion

    #region Level / Exp
    public int PlayerLevel => Data.PlayerLevel;
    public int Exp => Data.Exp;

    public void AddExp(int amount)
    {
        Data.Exp += amount;
        Managers.Event.Raise(EEventType.ExpChanged);

        while (Data.Exp >= GetExpToNextLevel(Data.PlayerLevel) && Data.PlayerLevel < MAX_PLAYER_LEVEL)
        {
            Data.Exp -= GetExpToNextLevel(Data.PlayerLevel);
            Data.PlayerLevel++;
            Data.SkillPoints += 1; // 레벨업 시 스킬 포인트 +1 (기획서 기반)
            Managers.Event.Raise(EEventType.LevelChanged);
            Managers.Event.Raise(EEventType.SkillPointChanged);
        }
    }

    int GetExpToNextLevel(int level) => level * 1000; // 임시 공식, 데이터 시트화 예정
    #endregion

    #region Suspicion
    public int Suspicion
    {
        get => Data.Suspicion;
        set
        {
            Data.Suspicion = Mathf.Clamp(value, 0, MAX_SUSPICION);
            Managers.Event.Raise(EEventType.SuspicionChanged);

            // 의심도 max 초과 → 도박장 추방
            if (Data.Suspicion >= MAX_SUSPICION)
                Managers.Gambling.HandleSuspicionExceeded();
        }
    }
    #endregion
}
