namespace SP.Framework
{
    public static class ManagerCenter
    {
        public readonly static TaskManager TaskMgr = ManagerFactory.Instance.CreateUpdateManager<TaskManager>();

        public readonly static GameNetworkManager NetMgr = ManagerFactory.Instance.CreateUpdateManager<GameNetworkManager>(); 

        public readonly static ResourceManager ResMgr = ManagerFactory.Instance.CreateManager<ResourceManager>();

        public readonly static SceneManager SceneMgr = ManagerFactory.Instance.CreateLateUpdateManager<SceneManager>();

        public readonly static UIManager UiMgr = ManagerFactory.Instance.CreateManager<UIManager>();

        public readonly static PopUpUIManager PopUpMgr = ManagerFactory.Instance.CreateManager<PopUpUIManager>();

        public readonly static SoundManager SoundMgr = ManagerFactory.Instance.CreateManager<SoundManager>();

        public readonly static PoolManager PoolMgr = ManagerFactory.Instance.CreateManager<PoolManager>();

        public readonly static ControllerManager ControllerMgr = ManagerFactory.Instance.CreateManager<ControllerManager>();

        public readonly static I18NManager I18NMgr = ManagerFactory.Instance.CreateManager<I18NManager>();

        public readonly static InputManager InputMgr = ManagerFactory.Instance.CreateUpdateManager<InputManager>();

        public static void Clear()
        {
            ManagerFactory.Instance.ClearMgr();
        }
    }
}