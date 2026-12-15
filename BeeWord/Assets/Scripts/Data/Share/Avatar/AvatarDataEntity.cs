using Slot.Config;
using SP.Base;

namespace Slot.Data
{
    public class AvatarDataEntity
    {
        public int AvatarId { get; private set; }
        public long Cd { get; private set; }
        public HeadIconCfg Cfg { get; private set; }

        public bool unLock { get; private set; }

        public bool isCurUseHead { get; private set; }
        
        public bool IsNew { get; private set; }

        private int timeId;

        public AvatarDataEntity(HeadIconCfg cfg)
        {
            Cfg = cfg;
            AvatarId = cfg.Id;
            Cd = 0;
            unLock = Cfg.AvatarType < 1;
            isCurUseHead = AvatarId == DataCenter.RoleData.CurRole.Logo;
            IsNew = false;
        }

        public int SortId()
        {
            return unLock ? -1 : 1;
        }

        public void UpdateData(long cd)
        {
            Cd += cd;
            if (Cfg.HeadTime <= 0)
            {
                unLock = true;
            }
            else
            {
                unLock = Cd > 0;
            }
            StartReduceTime();
        }

        public void SetNewFlag(bool isNew)
        {
            IsNew = isNew;
        }

        public void SetCurUseHead(bool curUse)
        {
            isCurUseHead = curUse;
        }

        public bool IsUnLock()
        {
            if (Cfg.AvatarType == 0) return true;

            var petList = DataCenter.PetData.GetPetList();
            int petId = Cfg.HeroId;
            var pet = petList.Find(p => p.CfgId == petId);
            if (pet != null)
            {
                return pet.IsUnlock();
            }
            return false;
        }


        private void StartReduceTime()
        {
            RemoveTimeSchedule();

            if (Cd <= 0) return;

            timeId = RETime.Instance.CreateSchedule(() =>
            {
                Cd--;
                if (Cd < 0)
                {
                    Cd = 0;
                    unLock = false;
                    DataEvent.AvatarContainer.TriggerEvent(AvatarEventType.TimeEnd, AvatarId);
                    RemoveTimeSchedule();
                }
            }, 1, true);
        }


        protected void RemoveTimeSchedule()
        {
            if (timeId > 0)
            {
                RETime.Instance.UnSchedule(timeId);
                timeId = 0;
            }
        }
    }
}