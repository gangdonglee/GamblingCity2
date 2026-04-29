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
}
