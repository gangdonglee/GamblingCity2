using UnityEngine.SceneManagement;
using static Define;

public class SceneManagerEx
{
    public BaseScene CurrentScene { get; private set; }

    public void RegisterScene(BaseScene scene)
    {
        CurrentScene = scene;
    }

    public void LoadScene(EScene scene)
    {
        Managers.Clear();
        SceneManager.LoadScene(scene.ToString());
    }

    public void Clear()
    {
        CurrentScene = null;
    }
}
