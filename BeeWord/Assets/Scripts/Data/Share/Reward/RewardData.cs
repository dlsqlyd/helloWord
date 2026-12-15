using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Slot.Config;

namespace Slot.Data
{
    public class RewardData
    { 
        public RewardType Type;
        public int Id;
        public int Lv;
        public long Count;
        public float rate;      //概率 百分比
        public long EquipPkId;
        public int Quality;
        public long MaxCount;   //最大数量
        public int UnlockChapter;   //解锁章节
        public bool IsShowRate = false;   //
        public RewardData(RewardType type, int id, long num)
        {
            this.Type = type;
            this.Id = id;
            this.Count = num;
        }

        public RewardData(int type,int id,long num)
        {
            this.Type = (RewardType)type;
            this.Id = id;
            this.Count = num;
        }

        public RewardData(RewardType type,int id,long num,long maxNum,int chapterId)
        {
            this.Type = type;
            this.Id = id;
            this.Count = num;
            this.MaxCount = maxNum;
            this.UnlockChapter = chapterId;
        }

        public RewardData(){}
    } 
}