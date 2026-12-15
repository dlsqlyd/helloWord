using System;
using System.Collections;
using System.Collections.Generic;
using BGame.Battle.TrueSync;

namespace BGame.Battle
{
    public class StatusComponent : ComponentBase
    {
        public long StatusFlag; //按位存取 可以记录32个状态 
        public int HandFlag; //（非buff控制的状态， 需要单独调接口 添加或者移除）按位存取 可以记录32个状态 
        public long StatusFlag1; //按位存取 可以记录32个状态  
        public bool IsStatusDirty;
        public override void Clear()
        {
            IsExecutable = true; 
            StatusFlag = 0;
            HandFlag = 0;
            StatusFlag1 = 0;
            IsStatusDirty = false;
        }

         public bool GetHandStatus(HandSpecialTag tag)
        {
            int num = (int) tag - 1;
            return (HandFlag & 1 << num) > 0;
        }

        public void SetHandStatus(HandSpecialTag tag, bool isflag)
        {
            if (isflag)
            {
                int num = (int) tag - 1;
                HandFlag = HandFlag | 1 << num;
            }
            else
            {
                int num = (int) tag - 1;
                HandFlag = HandFlag & ~(1 << num);
            }
        }

        public bool GetStatus(BuffSpecialTag tag)
        {
            if((int)tag <= 64)
            {
                int num = (int)tag - 1;
                return (StatusFlag & 1 << num) > 0;
            }
            else
            {
                BuffSpecialTag tempTag = tag - 64;
                int num = (int)tempTag - 1;
                return (StatusFlag1 & 1 << num) > 0;
            }
        }

        public void SetStatus(BuffSpecialTag tag, bool isflag)
        {
            if ((tag == BuffSpecialTag.Dizziness || tag == BuffSpecialTag.Paralysis) && GetStatus(BuffSpecialTag.ImmuneCtrl))
            {
                return;
            }
            if((int)tag <= 64)
            {
                if (isflag)
                {
                    int num = (int)tag - 1;
                    StatusFlag = StatusFlag | 1 << num;
                }
                else
                {
                    int num = (int)tag - 1;
                    StatusFlag = StatusFlag & ~(1 << num);
                }
            }
            else
            {
                BuffSpecialTag tempTag = tag - 64;
                if (isflag)
                {
                    int num = (int)tempTag - 1;
                    StatusFlag1 = StatusFlag1 | 1 << num;
                }
                else
                {
                    int num = (int)tempTag - 1;
                    StatusFlag1 = StatusFlag1 & ~(1 << num);
                }
            }

            //移除控制
            if (tag == BuffSpecialTag.ImmuneCtrl)
            {
                SetStatus(BuffSpecialTag.Dizziness, false);
                SetStatus(BuffSpecialTag.Paralysis, false);
            }
        }

        public void ClearAllStatus()
        {
            StatusFlag = 0;
            StatusFlag1 = 0;
        }
         
        #region 序列化与反序列化
        public override byte[] Serialize(bool isLog, ref string logstr)
        {
            using(ByteBuffer buffer = new ByteBuffer())
            {
                byte[] bytesStr = buffer.WriteBool(IsExecutable)
                .WriteInt64(StatusFlag) 
                .WriteBool(IsStatusDirty) 
                .Getbuffer();
                if (isLog)
                {
                   string log = string.Format("====StatusComponent Serialize hash{0}, {1}", MD5Tool.GetHashMD5(bytesStr), ToHashString());
                    BattleLog.Log(log);
                    logstr += log + "\n";
                }
                return bytesStr;
            }
        } 
        
        public override void Deserialize(byte[] bytes)
        {
            using(ByteBuffer buffer = new ByteBuffer(bytes))
            {
                this.IsExecutable = buffer.ReadBool();
                this.StatusFlag = buffer.ReadInt64();
                this.IsStatusDirty = buffer.ReadBool();
            }
        }
        #endregion
    }
}