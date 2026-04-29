using static Define;

public class GameScene : BaseScene
{
    protected override void Init()
    {
        base.Init();
        SceneType = EScene.GameScene;
        Managers.UI.ShowSceneUI<UI_GameScene>();

        // TODO: 플레이어 스폰, 맵 마커 등록, 데이터 시트 로드 보장
    }

    public override void Clear() { }
}
