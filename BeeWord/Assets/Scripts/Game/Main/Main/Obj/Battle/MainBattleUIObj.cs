#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using BGame.Battle;
using Slot.Config;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEngine;
namespace Slot.Battle
{ 
    public class MainBattleUIObj : UIObject
    { 
        public UIClickEvent btnTest;
        public Transform MainBattleTr;
        public Transform DungeonBattleHPTr;
        public Transform HPLayerTr;
        public override void Init()
        { 
            btnTest.AddClickListener(OnBtnTest);
        }

        public override void InitEventListener()
        {
            GameEvent.GeneralContainer.AddListener<FunctionType,int>(GeneralType.MapChange,OnMapChange);
            GameEvent.GeneralContainer.AddListener<bool>(GeneralType.ResetBattle,OnShowBattleHPLayer);
        }

        public override void RemoveEventListener()
        {
            GameEvent.GeneralContainer.RemoveListener<FunctionType,int>(GeneralType.MapChange,OnMapChange);
            GameEvent.GeneralContainer.RemoveListener<bool>(GeneralType.ResetBattle,OnShowBattleHPLayer);
        }

        private void OnShowBattleHPLayer(bool isShow)
        {
            HPLayerTr.SetActive(isShow);
        }

        private void OnMapChange(FunctionType function,int id)
        {
            MainBattleTr.SetActive(function == FunctionType.Title);
            bool showDuplicateHPMP = false;//function == FunctionType.TowerBattle || function == FunctionType.BossBattle;
            DungeonBattleHPTr.SetActive(showDuplicateHPMP);
        }

        private void OnBtnTest()
        {
            /* GameEvent.GeneralContainer.TriggerEvent(GeneralType.MapChange,FunctionType.TowerBattle,110001);*/
        }
    } 
}

#endif  // [disabled]
