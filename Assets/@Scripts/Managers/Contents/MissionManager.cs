using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 메인/서브 미션 관리. 서브 미션은 5~10분 간격으로 핸드폰(삐삐)으로 도착, 2분 후 자동 삭제.
/// </summary>
public class MissionManager
{
    public List<MissionRuntime> Inbox { get; private set; } = new List<MissionRuntime>();
    public MissionRuntime CurrentMission { get; private set; }

    float _nextSpawnTime;

    public void Init()
    {
        ScheduleNextSubmission();
    }

    public void Update()
    {
        // 서브 미션 자동 발급 (메인 스토리 진행 중엔 발급 X)
        if (Managers.Game.Data.IsMainStoryProgressing == false &&
            Time.unscaledTime >= _nextSpawnTime &&
            Managers.Game.IsInGameScene)
        {
            SpawnSubMission();
            ScheduleNextSubmission();
        }

        // 만료 처리
        for (int i = Inbox.Count - 1; i >= 0; i--)
        {
            var m = Inbox[i];
            if (m.State == EMissionState.Pending && Time.unscaledTime >= m.ExpireTime)
            {
                m.State = EMissionState.Expired;
                Inbox.RemoveAt(i);
            }
        }
    }

    void ScheduleNextSubmission()
    {
        _nextSpawnTime = Time.unscaledTime +
            Random.Range(SUBMISSION_INTERVAL_MIN_SEC, SUBMISSION_INTERVAL_MAX_SEC);
    }

    void SpawnSubMission()
    {
        var data = PickSubMissionByEvaluation(Managers.Game.Data.Evaluation);
        if (data == null) return;

        var rt = new MissionRuntime
        {
            MissionId = data.MissionId,
            Type = EMissionType.Sub,
            State = EMissionState.Pending,
            ExpireTime = Time.unscaledTime + SUBMISSION_TIMEOUT_SEC,
        };

        Inbox.Add(rt);
        Managers.Event.Raise(EEventType.PagerMessageReceived, rt);
    }

    MissionData PickSubMissionByEvaluation(int eval)
    {
        // TODO: 실제 데이터 시트 기반으로 평가도 구간별 풀에서 추첨
        foreach (var kv in Managers.Data.MissionDic)
            if (kv.Value.Type == EMissionType.Sub && kv.Value.RequiredEvaluation <= eval)
                return kv.Value;
        return null;
    }

    public bool TryAccept(int missionId)
    {
        var m = Inbox.Find(x => x.MissionId == missionId);
        if (m == null || m.State != EMissionState.Pending) return false;

        m.State = EMissionState.Accepted;
        CurrentMission = m;
        Managers.Event.Raise(EEventType.SubMissionAccepted, m);
        return true;
    }

    public void CompleteCurrent(bool success)
    {
        if (CurrentMission == null) return;
        CurrentMission.State = success ? EMissionState.Completed : EMissionState.Failed;

        if (success) Managers.Game.Data.Evaluation += 10;
        else         Managers.Game.Data.Evaluation = Mathf.Max(0, Managers.Game.Data.Evaluation - 10);

        Managers.Event.Raise(EEventType.SubMissionCompleted, CurrentMission);
        Inbox.Remove(CurrentMission);
        CurrentMission = null;
    }

    public void Clear()
    {
        Inbox.Clear();
        CurrentMission = null;
    }
}

[System.Serializable]
public class MissionRuntime
{
    public int MissionId;
    public Define.EMissionType Type;
    public Define.EMissionState State;
    public float ExpireTime;
    public Vector3 TargetPosition;
}
