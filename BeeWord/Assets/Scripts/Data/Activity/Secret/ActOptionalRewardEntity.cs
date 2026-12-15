using Slot.Config;
using System.Collections.Generic;

namespace Slot.Data
{
    public interface IActOptionalEntity
    {
        public int pos { get; }
        public int selectedIndex { get; }
        public int rewardsPoolCount { get; }
        public int tmpSelectIdx { get; set; }
        public void Reset();
    }

    public class ActOptionalRewardEntity
    {
        /// <summary>是否为自选道具</summary>
        public bool IsOptional { get; private set; }
        public List<Reward> Rewards { get; private set; }
        public PackageCfg PkgCfg { get; private set; }

        /// <summary>在奖励列表中是第几个道具  从0开始</summary>
        public int GroupIndex { get; private set; }

        /// <summary>被选中的第几个</summary>
        public int ChoosedIndex { get; private set; }

        private bool originIsOptional;

        public ActOptionalRewardEntity(PackageCfg pkgCfg, List<Reward> rewards, int groupIdx, bool bOptional)
        {
            PkgCfg = pkgCfg;
            Rewards = rewards;
            GroupIndex = groupIdx;
            IsOptional = bOptional;
            originIsOptional = bOptional;
            ChoosedIndex = bOptional ? -1 : 0;
        }

        public void SetChoosed(int idx)
        {
            ChoosedIndex = idx;
        }

        /// <summary>转换到固定奖励类型（只有当前礼包买完之后才会转）</summary>
        public void ChangeRewardType()
        {
            IsOptional = false;
        }

        public Reward GetChoosedReward()
        {
            if (ChoosedIndex < 0 || Rewards?.Count == 0) return null;
            return Rewards[ChoosedIndex];
        }

        public void Reset()
        {
            IsOptional = originIsOptional;
            ChoosedIndex = originIsOptional ? -1 : 0;
        }
    }

    public class ActSecretOptionalRewardEntity : IActOptionalEntity
    {
        private int m_pos;
        private int m_selectedIndex;
        private bool m_isOptional;
        private Reward m_reward;

        private List<List<Reward>> m_rewardsPool;

        public int pos => m_pos;
        public int selectedIndex => m_selectedIndex;

        public bool bSelected => m_selectedIndex >= 0;

        public Reward reward => m_reward;

        public bool isOptional => m_isOptional;

        public List<List<Reward>> rewardsPool => m_rewardsPool; // 奖池

        public int rewardsPoolCount => m_rewardsPool.Count;

        public int tmpSelectIdx { get; set; }

        public ActSecretOptionalRewardEntity(int _pos, bool isOptional)
        {
            m_pos = _pos;
            m_isOptional = isOptional;
        }

        public void Init(List<List<Reward>> rewardsPool)
        {
            m_rewardsPool = rewardsPool;
            m_selectedIndex = m_isOptional ? -1 : m_pos;
            if (m_isOptional) m_reward = null;
            m_reward = m_isOptional ? null : rewardsPool[m_selectedIndex][0];
            tmpSelectIdx = -1;
        }

        public void SetSelect(int selectIdx)
        {
            if (!m_isOptional) return;

            m_selectedIndex = selectIdx;
            tmpSelectIdx = -1;
            int rewardsPoolCount = m_rewardsPool.Count;
            if (selectIdx < 0 || rewardsPoolCount == 0)
            {
                m_reward = null;
                return;
            }

            if (selectIdx >= rewardsPoolCount) m_reward = m_rewardsPool[rewardsPoolCount - 1][0];
            else m_reward = m_rewardsPool[selectIdx][0];
        }

        public void SetTmpSelectIdx(int tmpIdx)
        {
            tmpSelectIdx = tmpIdx;
        }

        public void Reset()
        {
            if (!m_isOptional) return;

            m_selectedIndex = -1;
            tmpSelectIdx = -1;
            m_reward = null;
        }
    }

    public class ActNormalOptionalRewardEntity : IActOptionalEntity
    {
        private int m_pos;
        private int m_selectedIndex;
        private bool m_isOptional;
        private Reward m_reward;

        private List<Reward> m_rewardsPool;

        public int pos => m_pos;
        public int selectedIndex => m_selectedIndex;

        public bool bSelected => m_selectedIndex >= 0;

        public Reward reward => m_reward;

        public bool isOptional => m_isOptional;

        public List<Reward> rewardsPool => m_rewardsPool; // 奖池
        public int rewardsPoolCount => m_rewardsPool.Count;
        public int tmpSelectIdx { get; set; }

        public ActNormalOptionalRewardEntity(int _pos, bool isOptional)
        {
            m_pos = _pos;
            m_isOptional = isOptional;
        }

        public void Init(List<Reward> rewardsPool)
        {
            m_rewardsPool = rewardsPool;
            m_selectedIndex = m_isOptional ? -1 : m_pos;
            if (m_isOptional) m_reward = null;
            m_reward = m_isOptional ? null : rewardsPool[m_selectedIndex];
            tmpSelectIdx = -1;
        }

        public void SetSelect(int selectIdx)
        {
            if (!m_isOptional) return;

            m_selectedIndex = selectIdx;
            tmpSelectIdx = -1;
            int rewardsPoolCount = m_rewardsPool.Count;
            if (selectIdx < 0 || rewardsPoolCount == 0)
            {
                m_reward = null;
                return;
            }

            if (selectIdx >= rewardsPoolCount) m_reward = m_rewardsPool[rewardsPoolCount - 1];
            else m_reward = m_rewardsPool[selectIdx];
        }

        public void SetTmpSelectIdx(int tmpIdx)
        {
            tmpSelectIdx = tmpIdx;
        }

        public void Reset()
        {
            if (!m_isOptional) return;

            m_selectedIndex = -1;
            tmpSelectIdx = -1;
            m_reward = null;
        }
    }
}