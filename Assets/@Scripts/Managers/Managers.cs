using UnityEngine;

public class Managers : MonoBehaviour
{
    public static bool Initialized { get; private set; }

    private static Managers s_instance;
    public static Managers Instance { get { Init(); return s_instance; } }

    #region Contents

    private GameManager     _game     = new GameManager();
    private PlayerManager   _player   = new PlayerManager();
    private GamblingManager _gambling = new GamblingManager();
    private NPCManager      _npc      = new NPCManager();
    private MissionManager  _mission  = new MissionManager();
    private EconomyManager  _economy  = new EconomyManager();
    private SkillManager    _skill    = new SkillManager();
    private MapManager      _map      = new MapManager();
    private VehicleManager  _vehicle  = new VehicleManager();
    private InventoryManager _inventory = new InventoryManager();
    private EventManager    _event    = new EventManager();

    public static GameManager     Game      { get { return Instance?._game; } }
    public static PlayerManager   Player    { get { return Instance?._player; } }
    public static GamblingManager Gambling  { get { return Instance?._gambling; } }
    public static NPCManager      NPC       { get { return Instance?._npc; } }
    public static MissionManager  Mission   { get { return Instance?._mission; } }
    public static EconomyManager  Economy   { get { return Instance?._economy; } }
    public static SkillManager    Skill     { get { return Instance?._skill; } }
    public static MapManager      Map       { get { return Instance?._map; } }
    public static VehicleManager  Vehicle   { get { return Instance?._vehicle; } }
    public static InventoryManager Inventory { get { return Instance?._inventory; } }
    public static EventManager    Event     { get { return Instance?._event; } }

    #endregion

    #region Core

    private DataManager     _data     = new DataManager();
    private PoolManager     _pool     = new PoolManager();
    private ResourceManager _resource = new ResourceManager();
    private SceneManagerEx  _scene    = new SceneManagerEx();
    private SoundManager    _sound    = new SoundManager();
    private UIManager       _ui       = new UIManager();
    private SaveManager     _save     = new SaveManager();
    private InputManager    _input    = new InputManager();

    public static DataManager     Data     { get { return Instance?._data; } }
    public static PoolManager     Pool     { get { return Instance?._pool; } }
    public static ResourceManager Resource { get { return Instance?._resource; } }
    public static SceneManagerEx  Scene    { get { return Instance?._scene; } }
    public static SoundManager    Sound    { get { return Instance?._sound; } }
    public static UIManager       UI       { get { return Instance?._ui; } }
    public static SaveManager     Save     { get { return Instance?._save; } }
    public static InputManager    Input    { get { return Instance?._input; } }

    #endregion

    #region Language

    private static Define.ELanguage s_language = Define.ELanguage.Korean;
    public static Define.ELanguage Language
    {
        get { return s_language; }
        set { s_language = value; }
    }

    #endregion

    public static void Init()
    {
        if (s_instance == null && Initialized == false)
        {
            Initialized = true;

            GameObject go = GameObject.Find("@Managers");
            if (go == null)
            {
                go = new GameObject { name = "@Managers" };
                go.AddComponent<Managers>();
            }

            DontDestroyOnLoad(go);
            s_instance = go.GetComponent<Managers>();

            // 매니저 초기화 순서: Core → Contents
            s_instance._data.Init();
            s_instance._sound.Init();
            s_instance._save.Init();
            s_instance._input.Init();

            s_instance._game.Init();
            s_instance._economy.Init();
            s_instance._mission.Init();
            s_instance._skill.Init();
        }
    }

    void Update()
    {
        _input?.Update();
        _mission?.Update();
        _gambling?.Update();
    }

    public static void Clear()
    {
        Sound.Clear();
        Scene.Clear();
        UI.Clear();
        Pool.Clear();
        NPC.Clear();
        Mission.Clear();
        Gambling.Clear();
    }
}
