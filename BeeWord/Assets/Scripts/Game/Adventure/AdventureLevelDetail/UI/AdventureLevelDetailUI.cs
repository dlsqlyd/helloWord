using System;
using System.Collections.Generic;
using System.Text;
using Slot.Config;
using UnityEngine;
using SP.Framework;

namespace Slot.Game
{
    public class AdventureLevelDetailUI : AdventureLevelDetailUIBase
    {
        private const string PreviewMonsterSpinePrefabPath = "prefabs/ui/match/match_hero_spine.prefab";

        // 界面支持的怪物预览数量
        private const int PreviewMonsterCount = 3;

        // 当前显示的奖励数据
        private readonly List<Reward> _rewards = new List<Reward>();

        // 当前关卡Boss波次中的不重复怪物ID
        private List<int> _bossMonsterIds = new List<int>();

        // 当前关卡最终显示的怪物ID
        private List<int> _previewMonsterIds = new List<int>(PreviewMonsterCount);

        // 当前三个预览槽位持有的UI Spine实例
        private readonly GameObject[] _previewMonsterObjects = new GameObject[PreviewMonsterCount];

        // 复用的Boss技能文本构造器
        private readonly StringBuilder _skillDescriptionBuilder = new StringBuilder(256);

        // 当前显示的关卡配置
        private MainChapterCfg _chapterCfg;

        // 当前显示的关卡ID
        private int _currentLevelId;

        public override bool FullScreen => false;

        public override void Refresh()
        {
            base.Refresh();

            if (uiParams != null && uiParams.Length > 0)
            {
                var levelId = (int)uiParams[0];
                _currentLevelId = levelId;
            }
            else
            {
                Debug.LogError("冒险关卡详情缺少有效的LevelId参数", this);
                ClearView();
                return;
            }

            _chapterCfg = ConfigCenter.MainChapterCfgColl?.GetDataById(_currentLevelId);
            if (_chapterCfg == null)
            {
                Debug.LogError($"冒险关卡详情配置不存在 LevelId={_currentLevelId}", this);
                ClearView();
                return;
            }

            RefreshTexts();
            RefreshMonsterPreviews();
            RefreshSkillSection();
            RefreshRewards();
        }

        public override void LanguageChange()
        {
            base.LanguageChange();
            RefreshTexts();
            RefreshSkillSection();
            e_skillSectionTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText7);
        }

        public override void OnClose()
        {
            _currentLevelId = 0;
            _chapterCfg = null;
            _bossMonsterIds.Clear();
            _previewMonsterIds.Clear();
            ClearPreviewMonsterSlots();
            base.OnClose();
        }

        // 刷新标题 战力和固定区块文案
        private void RefreshTexts()
        {
            if (_chapterCfg == null)
                return;

            string chapterName = ConfigCenter.GetGlobalString(_chapterCfg.ChapterName);
            e_titleTxt.text = $"{chapterName} {_chapterCfg.Chapter}-{_chapterCfg.Stage}";
            e_powerTxt.text = GameUtils.Num2Str(_chapterCfg.StagePower);
            e_rewardTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMainChapterTips3);
        }

        // 按冒险主界面相同的优先级刷新怪物预览
        private void RefreshMonsterPreviews()
        {
            ClearPreviewMonsterSlots();
            if (!GameUtils.GetMainChapterLevelPreviewMonsterIds(_currentLevelId, PreviewMonsterCount,
                    out _previewMonsterIds, out _bossMonsterIds))
            {
                Debug.LogError($"冒险关卡详情怪物波次配置无效 LevelId={_currentLevelId}", this);
                return;
            }

            for (int i = 0; i < PreviewMonsterCount; i++)
            {
                RectTransform parent = GetPreviewMonsterParent(i);
                if (parent == null)
                {
                    Debug.LogError($"冒险关卡详情怪物预览节点缺失 Index={i}", this);
                    continue;
                }

                if (i >= _previewMonsterIds.Count)
                {
                    parent.gameObject.SetActive(false);
                    continue;
                }

                int monsterId = _previewMonsterIds[i];
                MonsterCfg monsterCfg = ConfigCenter.MonsterCfgColl?.GetDataById(monsterId);
                if (monsterCfg == null || string.IsNullOrEmpty(monsterCfg.Model))
                {
                    Debug.LogError($"冒险关卡详情怪物预览配置无效 MonsterId={monsterId}", this);
                    parent.gameObject.SetActive(false);
                    continue;
                }

                parent.gameObject.SetActive(true);
                LoadPreviewMonster(i, monsterCfg.Model, parent);
            }
        }

        // 返回指定怪物预览槽位的父节点 第一个槽位位于中间
        private RectTransform GetPreviewMonsterParent(int index)
        {
            switch (index)
            {
                case 0:
                    return e_previewMonster1Rtf;
                case 1:
                    return e_previewMonster2Rtf;
                case 2:
                    return e_previewMonster3Rtf;
                default:
                    return null;
            }
        }

        // 异步加载与冒险主界面相同的UI Spine怪物预览
        private void LoadPreviewMonster(int index, string model, RectTransform parent)
        {
            InstantiateGameObjectAsync(PreviewMonsterSpinePrefabPath, parent, previewObject =>
            {
                if (previewObject == null)
                {
                    Debug.LogError($"冒险关卡详情怪物预览模板加载失败 Path={PreviewMonsterSpinePrefabPath}", this);
                    return;
                }

                if (closed)
                {
                    ReleaseGameObject(previewObject);
                    return;
                }

                var spineObject = previewObject.GetComponent<UISpineRoleObject>();
                if (spineObject == null)
                {
                    ReleaseGameObject(previewObject);
                    Debug.LogError($"冒险关卡详情怪物预览模板缺少UISpineRoleObject Index={index}", this);
                    return;
                }

                previewObject.transform.localScale = Vector3.one;
                _previewMonsterObjects[index] = previewObject;
                spineObject.SetSpine($"Assets/GameRes/spines/monster/{model}/{model}_SkeletonData.asset", null, showShadow: true);
            });
        }

        // 根据Boss波次中的首个怪物刷新技能说明
        private void RefreshSkillSection()
        {
            bool hasBoss = _bossMonsterIds.Count > 0;
            e_middleSectionGo.SetActive(hasBoss);
            if (!hasBoss)
            {
                e_skillTxt.text = string.Empty;
                return;
            }

            MonsterCfg bossCfg = ConfigCenter.MonsterCfgColl.GetDataById(_bossMonsterIds[0]);
            string skillDescription = BuildBossSkillDescription(bossCfg);
            e_skillTxt.text = skillDescription;
            if (string.IsNullOrEmpty(skillDescription))
                Debug.LogError($"主线关卡详情Boss技能配置无效 LevelId={_currentLevelId} MonsterId={_bossMonsterIds[0]}", this);
        }

        // 构造Boss主动技能文案 没有额外技能时回退到首个技能
        private string BuildBossSkillDescription(MonsterCfg bossCfg)
        {
            _skillDescriptionBuilder.Clear();
            if (bossCfg?.SkillGroup == null || bossCfg.SpriteSkillLv == null ||
                bossCfg.SkillGroup.Count == 0 || bossCfg.SkillGroup.Count != bossCfg.SpriteSkillLv.Count)
                return string.Empty;

            int startIndex = bossCfg.SkillGroup.Count > 1 ? 1 : 0;
            for (int i = startIndex; i < bossCfg.SkillGroup.Count; i++)
            {
                SkillCfg skillCfg = ConfigCenter.SkillCfgColl.GetDataBySkillSkillLevel(bossCfg.SkillGroup[i], bossCfg.SpriteSkillLv[i]);
                SkillLanguageCfg languageCfg = skillCfg == null ? null : ConfigCenter.SkillLanguageCfgColl?.GetDataById(skillCfg.Id);
                if (languageCfg == null)
                    continue;

                if (_skillDescriptionBuilder.Length > 0)
                    _skillDescriptionBuilder.Append('\n');
                if (!string.IsNullOrEmpty(languageCfg.SkillName))
                {
                    _skillDescriptionBuilder.Append(languageCfg.SkillName);
                    _skillDescriptionBuilder.Append(':');
                }

                _skillDescriptionBuilder.Append(languageCfg.SkillDescription);
            }

            return _skillDescriptionBuilder.ToString();
        }

        // 刷新通关奖励
        private void RefreshRewards()
        {
            _rewards.Clear();
            if (_chapterCfg.Reward != null)
                _rewards.AddRange(_chapterCfg.Reward);

            e_dropScroll.RefillCells(_rewards.Count);
        }

        // 清理界面显示状态
        private void ClearView()
        {
            _currentLevelId = 0;
            _chapterCfg = null;
            _bossMonsterIds.Clear();
            _previewMonsterIds.Clear();
            _rewards.Clear();
            ClearPreviewMonsterSlots();
            e_titleTxt.text = string.Empty;
            e_powerTxt.text = string.Empty;
            e_skillTxt.text = string.Empty;
            e_middleSectionGo.SetActive(false);
            e_dropScroll.RefillCells(0);
        }

        // 清理指定怪物预览槽位
        private void ClearPreviewMonster(int index)
        {
            if (index < 0 || index >= _previewMonsterObjects.Length)
                return;

            GameObject previewObject = _previewMonsterObjects[index];
            _previewMonsterObjects[index] = null;
            if (previewObject != null)
                ReleaseGameObject(previewObject);
        }

        // 清理全部怪物预览槽位
        private void ClearPreviewMonsterSlots()
        {
            for (int i = 0; i < _previewMonsterObjects.Length; i++)
            {
                ClearPreviewMonster(i);
                RectTransform parent = GetPreviewMonsterParent(i);
                if (parent != null)
                    parent.gameObject.SetActive(false);
            }
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        protected override void OnDropScrollInit(BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            if (rewardCell == null)
            {
                Debug.LogError("冒险关卡详情奖励Cell类型错误", this);
                return;
            }

            rewardCell.SetParentUI(this);
            rewardCell.InitShowTipsClickListener();
        }

        protected override void OnDropScrollRefresh(int idx, BaseCell baseCell)
        {
            var rewardCell = baseCell as RewardCell;
            if (rewardCell == null || idx < 0 || idx >= _rewards.Count)
                return;

            rewardCell.Refresh(_rewards[idx]);
            if (_rewards.Count > 5)
                return;

            var dropScroll = e_dropScroll as REScrollRectCommon;
            if (dropScroll == null)
            {
                Debug.LogError("冒险关卡详情奖励列表类型错误", this);
                return;
            }

            rewardCell.RefreshCellCenterPos(dropScroll, _rewards.Count);
        }
    }
}
