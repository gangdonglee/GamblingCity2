public abstract class UI_Scene : UI_Base
{
    public override bool Init()
    {
        if (base.Init() == false) return false;
        Managers.UI.SetCanvas(gameObject, sort: false);
        return true;
    }
}
