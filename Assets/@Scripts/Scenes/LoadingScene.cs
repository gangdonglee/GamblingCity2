using static Define;

public class LoadingScene : BaseScene
{
    protected override void Init()
    {
        base.Init();
        SceneType = EScene.LoadingScene;
        // TODO: Addressables 로드 진행도 → UI_LoadingScene 으로 표시
        Managers.Scene.LoadScene(EScene.GameScene);
    }

    public override void Clear() { }
}
