using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Google.Protobuf.Collections;
using Slot.Config;
using System.Linq;
using Qd.Proto;

namespace Slot.Data
{
    public class FashionEntity
    {
        public long CreateAt { get; private set; } //获取时间
        public int CfgId { get; private set; }
        public int Part { get; private set; }
        public bool IsNew { get; private set; }
        public EquipResourceCfg Cfg { get; private set; }

        public FashionEntity(DressPer info, bool isNew = false)
        {
            CfgId = info.CfgId;
            CreateAt = info.CreateAt;
            Cfg = ConfigCenter.EquipResourceCfgColl.GetDataById(CfgId);
            Part = Cfg.EquipPart;
            IsNew = isNew;
            TranslateCfgId();
        }

        public bool IsNewFashion()
        {
            return IsNew;
        }

        public void SetNewFashion(bool isNew)
        {
            IsNew = isNew;
        }

        public void TranslateCfgId()
        {
            if (Cfg.SameEquip == 0) return;
            CfgId = Cfg.SameEquip;
            Cfg = ConfigCenter.EquipResourceCfgColl.GetDataById(CfgId);
        }
    }
}
