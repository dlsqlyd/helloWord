using System.Collections;
using System.Collections.Generic;
using System.Linq;
using Google.Protobuf;
using Google.Protobuf.Collections;
using Qd.Proto;
using Slot.Config; 
using SP.Framework; 
namespace Slot.Data {
    public class FightBaseDataHub : BaseData 
    {
        //当前选择的战车
        public int SelectId {get;private set;}
        private Dictionary<int,BaseCar> battleCars = new Dictionary<int, BaseCar>();
        public override void HandleSync(RspSync syncData)
        {
            SelectId = syncData.BattleCarMgr.Select;
            battleCars.Clear();
            foreach(var key in syncData.BattleCarMgr.Cars.Keys)
            {
                BattleCar battleCar = syncData.BattleCarMgr.Cars[key];
                battleCars.Add(key,new BaseCar(){Id = battleCar.Id,Lv = battleCar.Lv,Num = battleCar.Num ,OwnerAt = battleCar.OwnerAt});
            }
        }

        /// <summary>
        /// 添加一辆战车
        /// </summary> 
        public void AddCars(int id,int lv,long num)
        {
            if(battleCars.TryGetValue(id,out var selfCar))
            {
                selfCar.Num += num;
            }
            else
            {
                BaseCar baseCar = new BaseCar();
                baseCar.Id = id;
                baseCar.Num = num;
                baseCar.Lv = lv;
                baseCar.OwnerAt = 0; 
                battleCars.Add(id , baseCar);
            }
        } 

        protected override void InitEventListener()
        {
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleCarSelect, HandleFormSelect);
            DataEvent.GameMsgContainer.AddListener<IMessage>(RspGameMsg.RspBattleCarLvUp, HandleBattleCarLvUp);
        }

        protected override void RemoveEventListener()
        {
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleCarSelect, HandleFormSelect);
            DataEvent.GameMsgContainer.RemoveListener<IMessage>(RspGameMsg.RspBattleCarLvUp, HandleBattleCarLvUp);
        }

        private void HandleFormSelect(IMessage message)
        {
            RspBattleCarSelect rspForm = (RspBattleCarSelect)message;
            if(rspForm.Status == 0)
            {
                SelectId = rspForm.Id;
                DataEvent.MainContainer.TriggerEvent(MainDataType.BaseCardRefresh);
            }
        } 

        /// <summary>
        /// 获取所有的基地车
        /// </summary> 
        public IEnumerable<BaseCar> GetCars ()
        {
            if(battleCars == null)
                return null;
            return battleCars.Values.AsEnumerable();
        }
        /// <summary>
        /// 获取基地车
        /// </summary> 
        public BaseCar GetBaseCar(int id)
        {
            if(battleCars.TryGetValue(id,out var card))
                return card;
            return null;
        }

        /// <summary>
        /// 判断是否有战车
        /// </summary> 
        public bool ContainsCar(int id)
        {
            return battleCars.ContainsKey(id);
        }

        /// <summary>
        /// 获取默认卡车
        /// </summary> 
        public BaseCar GetDefaultCar()
        {
            if(battleCars.TryGetValue(SelectId,out var card))
                return card;
            return null;
        }

        private void HandleBattleCarLvUp(IMessage message)
		{
			RspBattleCarLvUp carLvUp  = (RspBattleCarLvUp)message;
			if(carLvUp.Status == 0)
			{   
                BaseCar baseCar = battleCars[carLvUp.Id];
                baseCar.Lv = carLvUp.Lv;
                int lastLv = baseCar.Lv - 2;
                BattleCarCfg battleCar = ConfigCenter.BattleCarCfgColl.GetDataById(carLvUp.Id);
                int selfCar = battleCar.LevelUpCost1[lastLv];
                int itemNum = battleCar.LevelUpCost2[lastLv];
                //移除多余的
                baseCar.Num -= selfCar;
                DataCenter.BagData.ReduceItem(ItemConst.Experiment,itemNum);
                DataEvent.MainContainer.TriggerEvent(MainDataType.BaseCardUpLevel); 
			}	
		}
          //战车数据结构
        public class BaseCar
        {
            public int Id;
            public int Lv;
            public long Num;
            //获取时间
            public long OwnerAt;

            public long LogicNum()
            {
                return Num - 1;
            }
            public int LogicLv()
            {
                return Lv - 1;
            }
        }
    }
}
