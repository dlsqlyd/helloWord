using System;
using SP.Framework;

namespace Slot.Game
{
    public static class GameCenter
    {
#if Mr_MiNi
        public static IMrAdapter MrAdapter;
#endif
        
        public static int LoadFlag = 0;
        public static void StartGame()
        {
            UnityEngine.Debug.Log("[BeeWord] GameCenter.StartGame");
            var taskContainer = new TaskContainer();

            var initApplicationTask = new InitApplicationTask();
            taskContainer.AddTask(initApplicationTask);

            var initI18NTask = new InitI18NTask();
            taskContainer.AddTask(initI18NTask);

            var initCfgTask = new InitConfigTask();
            taskContainer.AddTask(initCfgTask);

            var initDataTask = new InitDataTask();
            taskContainer.AddTask(initDataTask);

            var initControllerTask = new InitControllerTask();
            taskContainer.AddTask(initControllerTask);

            var initUiTask = new InitUiTask();
            taskContainer.AddTask(initUiTask);

            // var initBattleTask = new InitBattleTask();
            // taskContainer.AddTask(initBattleTask);

            var initSoundTask = new InitSoundTask();
            taskContainer.AddTask(initSoundTask);

            var enterLoginTask = new EnterLoginTask();
            taskContainer.AddTask(enterLoginTask);

            ManagerCenter.TaskMgr.AddContainer(taskContainer);
            taskContainer.RunTask();
        }

        public static void ClearGame()
        {
            LoadFlag = 0;
            var taskContainer = new TaskContainer();

            var clearManagerTask = new ClearManagerTask();
            taskContainer.AddTask(clearManagerTask);

            var clearDataTask = new ClearDataTask();
            taskContainer.AddTask(clearDataTask);

            var clearConfigTask = new ClearConfigTask();
            taskContainer.AddTask(clearConfigTask);

            var clearGameTask = new ClearGameTask();
            taskContainer.AddTask(clearGameTask);

            ManagerCenter.TaskMgr.AddContainer(taskContainer);
            taskContainer.RunTask();
        }
    }
}