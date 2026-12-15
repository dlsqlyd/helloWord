using System;
using System.Collections.Generic;

namespace BGame.Battle
{   
    // 指令数据， 战斗完结束后 传给服务器做 数据校验 判断是否作弊
    public enum INPUT_TYPE
    {
        DEFAULT = 0,
        MOVE, //移动
        SKILL,//释放技能
        AUTOBATTLE,//是否开启自动战斗
        ADDSKILL,//技能三选一
        OverGame,//提前结束游戏
        ADDFORMATIONHERO,//在指定城墙站位上阵英雄 EntityId为站位 SkillId为HeroMergeId JoyDirX为星级
    }

    //参数最大化， 执行的时候 根据INPUT_TYPE自取
    public struct InputData
    {
        public InputData(Qd.Proto.InputCommand pb)
        {
            this.InputType = (INPUT_TYPE)pb.InputType;
            this.EntityId = pb.EntityId;
            this.FrameIndx = pb.FrameIndx;
            this.JoyDirX = pb.JoyDirX;
            this.SkillId = pb.SkillId;
            this.IsAuto = pb.IsAuto;
            List<InputSkillData> skills = new List<InputSkillData>();
            if (pb.SelectSkills != null)
            {
                for (int i = 0; i < pb.SelectSkills.Count; i++)
                {
                    skills.Add(new InputSkillData(pb.SelectSkills[i]));
                }
            }
            List<InputBookData> books = new List<InputBookData>();
            if (pb.SelectBooks != null)
            {
                for (int i = 0; i < pb.SelectBooks.Count; i++)
                {
                    books.Add(new InputBookData(pb.SelectBooks[i]));
                }
            }

            this.selectSkills = skills.ToArray();
            this.selectBooks = books.ToArray();
            this.Idx = pb.Idx;
        }

        public InputData(INPUT_TYPE inputType, int entityId, int frameIdx, int idx)
        {
            this.InputType = inputType;
            this.EntityId = entityId;
            if (inputType == INPUT_TYPE.OverGame)
                this.FrameIndx = frameIdx;
            else
                this.FrameIndx = frameIdx + 1;
            this.JoyDirX = 0;
            this.SkillId = 0;
            this.IsAuto = false;
            this.selectSkills = new InputSkillData[] {};
            this.selectBooks = new InputBookData[] {};
            this.Idx = idx;
        }
        public JInt EntityId;
        public JInt FrameIndx;//执行帧率
        public INPUT_TYPE InputType;
        public JInt JoyDirX;
        public JInt SkillId;
        public InputSkillData[] selectSkills;
        public InputBookData[] selectBooks;
        public bool IsAuto;
        public JInt Idx;
    }

    public struct InputSkillData
    {

        public InputSkillData(Qd.Proto.InputSkillPbData data)
        {
            this.GrowId = data.GrowId;
            this.StarLv = data.StarLv;
            this.SkillLv = data.SkillLv;
        }

        public InputSkillData(int growId, int starLv, long skillLv)
        {
            this.GrowId = growId;
            this.StarLv = starLv;
            this.SkillLv = skillLv;
        }
        public JInt GrowId;
        public JInt StarLv;
        public JLong SkillLv;
    }
    public struct InputBookData
    {
        public InputBookData(Qd.Proto.InputBookPbData data)
        {
            this.BookId = data.BookId;
            this.BookLv = data.BookLv;
        }
        public InputBookData(int bookId, int bookLv)
        {
            this.BookId = bookId;
            this.BookLv = bookLv;
        }
        public JInt BookId;
        public JInt BookLv;
    }
}