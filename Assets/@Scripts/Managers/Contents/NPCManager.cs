using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 도박꾼 NPC(친밀도/팀 결성) 및 일반 NPC(딜러/경찰) 풀 관리.
/// </summary>
public class NPCManager
{
    public Dictionary<int, GamblerRuntime> Gamblers { get; private set; } = new Dictionary<int, GamblerRuntime>();
    public GamblerRuntime CurrentTeammate { get; private set; }

    public void RegisterGambler(int gamblerId)
    {
        if (Gamblers.ContainsKey(gamblerId)) return;
        if (Managers.Data.GamblerDic.TryGetValue(gamblerId, out var data) == false) return;

        Gamblers[gamblerId] = new GamblerRuntime
        {
            GamblerId = gamblerId,
            Friendship = 0,
            Personality = data.Personality,
            Level = 1,
        };
    }

    public void AddFriendship(int gamblerId, int amount)
    {
        if (Gamblers.TryGetValue(gamblerId, out var rt) == false) return;
        rt.Friendship = Mathf.Clamp(rt.Friendship + amount, 0, MAX_FRIENDSHIP);

        if (CurrentTeammate?.GamblerId == gamblerId && rt.Friendship < FRIENDSHIP_LEAVE_THRESHOLD)
            BreakTeam();
    }

    public bool TryFormTeam(int gamblerId)
    {
        if (CurrentTeammate != null) return false;
        if (Gamblers.TryGetValue(gamblerId, out var rt) == false) return false;
        if (rt.Friendship < FRIENDSHIP_TEAM_THRESHOLD) return false;

        CurrentTeammate = rt;
        Managers.Event.Raise(EEventType.TeamChanged);
        return true;
    }

    public void BreakTeam()
    {
        CurrentTeammate = null;
        Managers.Event.Raise(EEventType.TeamChanged);
    }

    public void Clear()
    {
        Gamblers.Clear();
        CurrentTeammate = null;
    }
}

[System.Serializable]
public class GamblerRuntime
{
    public int GamblerId;
    public int Friendship;
    public Define.EGamblerPersonality Personality;
    public int Level;
    public int SkillPoints;
}
