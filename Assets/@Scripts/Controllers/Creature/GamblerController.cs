using static Define;

/// <summary>
/// 도박꾼 NPC. 도박 중에는 PokerAI 의 결정에 따라 움직이고,
/// 월드 상에서는 일반 NPC처럼 도시 내 위치/행동.
/// </summary>
public class GamblerController : CreatureController
{
    public int GamblerId;
    public EGamblerPersonality Personality;

    public override bool Init()
    {
        if (base.Init() == false) return false;
        ObjectType = EObjectType.Gambler;
        return true;
    }
}
