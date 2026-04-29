using System.Collections.Generic;
using UnityEngine;
using static Define;

/// <summary>
/// 도박도시 맵(구역 A/B/C)의 잠금/해금, 건물 위치, 미니맵 마커 관리.
/// </summary>
public class MapManager
{
    public Dictionary<EZoneType, bool> ZoneUnlocked { get; private set; } = new Dictionary<EZoneType, bool>
    {
        { EZoneType.Call, true },   // 시작 시 콜(쉬움) 구역만 개방
        { EZoneType.Half, false },
        { EZoneType.AllIn, false },
    };

    public List<MapMarker> Markers { get; private set; } = new List<MapMarker>();

    public void UnlockZone(EZoneType zone) => ZoneUnlocked[zone] = true;

    public bool IsZoneUnlocked(EZoneType zone) => ZoneUnlocked.TryGetValue(zone, out var u) && u;

    public void AddMarker(MapMarker marker) => Markers.Add(marker);
    public void RemoveMarker(MapMarker marker) => Markers.Remove(marker);

    public void Clear()
    {
        Markers.Clear();
    }
}

public class MapMarker
{
    public Define.EVenueType VenueType;
    public Vector3 WorldPosition;
    public string DisplayName;
    public int RefId;
}
