using System.Collections.Generic;
using BGame.Battle;
using Slot.Config;
using Slot.Data;
using UnityEngine;
using UnityEngine.UI;

namespace Slot.Game
{
    public class BattleHeroDetailUI : BattleHeroDetailUIBase
    {
        private const string HeroPreviewPrefabPath = "prefabs/ui/match/match_hero_spine.prefab";

        // 技能槽显示顺序 界面顺序与HeroMergeSkillSlot枚举顺序不同
        private readonly HeroMergeSkillSlot[] _skillSlotDisplayOrder =
        {
            HeroMergeSkillSlot.NormalAttack,
            HeroMergeSkillSlot.PassiveSkill1,
            HeroMergeSkillSlot.ActiveSkill,
            HeroMergeSkillSlot.PassiveSkill2,
        };
        // 技能槽类型名 与_skillSlotDisplayOrder逐项对应
        // private readonly string[] _skillTypeNames = { "基础", "被动", "大招", "被动" };
        private readonly string[] _skillTypeNames = { GlobalLanguageId.ConfMatch3CodeText8, GlobalLanguageId.ConfMatch3CodeText10, 
            GlobalLanguageId.ConfMatch3CodeText9, GlobalLanguageId.ConfMatch3CodeText10 };
        // 基础属性Cell
        private BattleHeroDetailAttrCell[] _baseAttributeCells;
        // 其他属性Cell
        private BattleHeroDetailAttrCell[] _otherAttributeCells;
        // 战前预览的临时属性组件 每次读取后归还内部属性对象
        private readonly AttrComponent _previewAttributes = new AttrComponent();
        // 技能Cell
        private BattleHeroDetailSkillCell[] _skillCells;
        // 当前英雄预览实例
        private GameObject _heroPreviewObject;
        // 当前英雄预览异步请求代际
        private int _heroPreviewGeneration;
        public override void Init()
        {
            base.Init();
            _baseAttributeCells = e_baseAttrContentRtf.GetComponentsInChildren<BattleHeroDetailAttrCell>(true);
            _otherAttributeCells = e_otherAttrContentRtf.GetComponentsInChildren<BattleHeroDetailAttrCell>(true);
            _skillCells = e_skillContentRtf.GetComponentsInChildren<BattleHeroDetailSkillCell>(true);
            for (int i = 0; i < _baseAttributeCells.Length; i++)
                _baseAttributeCells[i].SetParentUI(this);
            for (int i = 0; i < _otherAttributeCells.Length; i++)
                _otherAttributeCells[i].SetParentUI(this);
            for (int i = 0; i < _skillCells.Length; i++)
                _skillCells[i].SetParentUI(this);
        }

        public override void Refresh()
        {
            ClearHeroPreview();
            if (!TryResolveHero(out HeroMergeCfg mergeCfg, out HeroCfg heroCfg, out int star, out int starRate))
            {
                Debug.LogError("英雄详情缺少有效的英雄数据", this);
                CloseUI(false);
                return;
            }

            RefreshHeader(mergeCfg, heroCfg, star);
            if (!TryRefreshAttributes(mergeCfg, heroCfg, star, starRate))
                return;
            RefreshSkills(mergeCfg);
            LoadHeroPreview(mergeCfg.Model);
        }

        public override void LanguageChange()
        {
            if (!TryResolveHero(out HeroMergeCfg mergeCfg, out HeroCfg heroCfg, out int star, out int starRate))
                return;

            RefreshHeader(mergeCfg, heroCfg, star);
            if (!TryRefreshAttributes(mergeCfg, heroCfg, star, starRate))
                return;
            RefreshSkills(mergeCfg);
            e_baseAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText11);
            e_otherAttrTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText12);
            e_skillTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfMatch3PrefabText13);
        }

        public override void InitEventListener()
        {
            DataEvent.EquipContainer.AddListener(EquipEventType.EquipBagDataChanged, OnEquipChanged);
        }

        public override void RemoveEventListener()
        {
            DataEvent.EquipContainer.RemoveListener(EquipEventType.EquipBagDataChanged, OnEquipChanged);
        }

        private void OnEquipChanged()
        {
            if (BattleAttributes == null && TryResolveHero(out HeroMergeCfg mergeCfg, out HeroCfg heroCfg, out int star, out int starRate))
                TryRefreshAttributes(mergeCfg, heroCfg, star, starRate);
        }

        public override void OnClose()
        {
            ClearHeroPreview();
            base.OnClose();
        }

        protected override void OnCloseBtn()
        {
            CloseUI();
        }

        // 从HeroMerge配置ID和星级参数解析英雄上下文
        private bool TryResolveHero(out HeroMergeCfg mergeCfg, out HeroCfg heroCfg, out int star, out int starRate)
        {
            mergeCfg = null;
            heroCfg = null;
            star = 0;
            starRate = 0;
            if (uiParams == null || uiParams.Length < 2)
                return false;

            int heroMergeId = uiParams[0] is int mergeId ? mergeId : 0;
            star = uiParams[1] is int starValue ? Mathf.Max(0, starValue) : 0;
            mergeCfg = ConfigCenter.HeroMergeCfgColl?.GetDataById(heroMergeId);
            if (mergeCfg == null)
                return false;
            heroCfg = ConfigCenter.HeroCfgColl.GetDataById(mergeCfg.HeroId);
            if (heroCfg == null)
                return false;

            ConstCfg starRateCfg = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.starRate);
            if (starRateCfg == null || starRateCfg.Value <= 0)
            {
                Debug.LogError($"英雄详情星级攻击倍率配置无效 ConstId={ConstCfgId.starRate}", this);
                return false;
            }
            starRate = starRateCfg.Value;
            return true;
        }

        // 刷新英雄名称职业星级和品质倍率
        private void RefreshHeader(HeroMergeCfg mergeCfg, HeroCfg heroCfg, int star)
        {
            HeroLanguageCfg languageCfg = ConfigCenter.HeroLanguageCfgColl?.GetDataById(heroCfg.Id);
            e_nameTxt.text = string.IsNullOrEmpty(languageCfg?.Name) ? heroCfg.Model : languageCfg.Name;
            e_starTxt.text = star.ToString();
            ConstCfg starRateCfg = ConfigCenter.ConstCfgColl.GetDataById((int)ConstCfgId.starRate);
            e_attrRateTxt.text = GetStarAttackRateText(star, starRateCfg.Value);
            var bgName = GameUtils.GetHeroDetailBgName(mergeCfg.Quality);
            var hasBg = !string.IsNullOrEmpty(bgName);
            e_headerQualityImg.enabled = hasBg;
            if (hasBg)
                SetImageSprite(e_headerQualityImg, GameConst.ImageCommonQualityPath, bgName);
            
            //底座设置
            // e_heroQualityBottomImg
            var  bottomQualityName = GameUtils.GetAdventureBottomName(mergeCfg.Quality);
            SetImageSprite(e_heroQualityBottomImg, GameConst.ImageAdventurePath, bottomQualityName);
            RefreshProfessionIcon((PROFESSION_TYPE)heroCfg.Class);
        }
        
        // 拼接星级攻击加成文本 属性名取属性语言包 缺失时回退属性表
        private string GetStarAttackRateText(int star, int starRate)
        {
            int attackAttributeId = (int)AttributeType.AdDmg * 10;
            AttributesLanguageCfg attackLanguageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(attackAttributeId);
            AttributesCfg attackCfg = ConfigCenter.AttributesCfgColl.GetDataById(attackAttributeId);
            string attackName = string.IsNullOrEmpty(attackLanguageCfg.AttribName) ? attackCfg.Attrib : attackLanguageCfg.AttribName;
            if (string.IsNullOrEmpty(attackName))
            {
                Debug.LogError($"英雄详情缺少攻击属性名称配置 Id={attackAttributeId}", this);
                attackName = nameof(AttributeType.AdDmg);
            }

            float attackRate = star <= 0 ? 0f : star * (starRate / 1000f * 100f);
            return $"{attackName} +{attackRate:0.#}%";
        }

        private IReadOnlyDictionary<AttributeType, long> BattleAttributes =>
            uiParams.Length > 2 ? (IReadOnlyDictionary<AttributeType, long>)uiParams[2] : null;

        // 按BattleConst分组顺序刷新基础属性和其他属性
        private bool TryRefreshAttributes(HeroMergeCfg mergeCfg, HeroCfg heroCfg, int star, int starRate)
        {
            var battleAttributes = BattleAttributes;
            if (battleAttributes == null &&
                !AdventureController.Instance.TryBuildMatchHeroPreviewAttributes(heroCfg, _previewAttributes))
            {
                CloseUI(false);
                return false;
            }

            long GetAttributeValue(int attributeId)
            {
                AttributeType type = (AttributeType)(attributeId / 10);
                if (battleAttributes != null)
                    return battleAttributes.TryGetValue(type, out long value) ? value : 0;

                long previewValue = AttrManager.GetAllAttrVal(_previewAttributes, type, false);
                previewValue = BattleCalcUtils.ApplyHeroMergeAttributeRate(previewValue, type, mergeCfg.AttributeRate);
                return BattleCalcUtils.ApplyHeroStarAttackRate(previewValue, type, star, starRate);
            }
        
            int baseAttrCount = BattleConst.BaseAttrIds.Count;
            for (int i = 0; i < _baseAttributeCells.Length; i++)
            {
                bool hasAttribute = i < baseAttrCount;
                _baseAttributeCells[i].gameObject.SetActive(hasAttribute);
                if (!hasAttribute)
                    continue;

                int attributeId = BattleConst.BaseAttrIds[i];
                _baseAttributeCells[i].Refresh(attributeId, GetAttributeValue(attributeId));
            }

            for (int i = 0; i < BattleConst.OtherAttrIds.Count; i++)
            {
                int attributeId = BattleConst.OtherAttrIds[i];
                _otherAttributeCells[i].Refresh(attributeId, GetAttributeValue(attributeId));
            }

            PROFESSION_TYPE profession = (PROFESSION_TYPE)heroCfg.Class;
            bool hasProfessionAttribute = BattleCalcUtils.TryGetProfessionAttributeTypes(profession,
                out AttributeType professionDamageType, out _);
            int professionAttributeId = (int)professionDamageType * 10;
            int professionCellIndex = BattleConst.OtherAttrIds.Count;
            _otherAttributeCells[professionCellIndex].gameObject.SetActive(hasProfessionAttribute);
            if (hasProfessionAttribute)
                _otherAttributeCells[professionCellIndex].Refresh(professionAttributeId, GetAttributeValue(professionAttributeId));
            if (battleAttributes == null)
                _previewAttributes.Clear();
            return true;
        }

        // 按职业异步刷新新职业图集图标
        private void RefreshProfessionIcon(PROFESSION_TYPE profession)
        {
            string iconName = GameUtils.GetProfessionIconName(profession);
            SetImageSprite(e_professionImg, GameConst.ImageProfessionPath, iconName);
        }

        // 按策划要求的界面顺序刷新技能 基础 被动1 大招 被动2
        private void RefreshSkills(HeroMergeCfg mergeCfg)
        {
            for (int i = 0; i < _skillCells.Length; i++)
            {
                // 界面第i格对应_skillSlotDisplayOrder[i]槽位 配置下标必须按槽位取 不能直接用i取SkillGroup
                bool hasSlot = i < _skillSlotDisplayOrder.Length;
                HeroMergeSkillSlot skillSlot = hasSlot ? _skillSlotDisplayOrder[i] : HeroMergeSkillSlot.NormalAttack;
                int slotIndex = (int)skillSlot;
                bool validSlot = hasSlot && mergeCfg.SkillGroup != null && mergeCfg.SpriteSkillLv != null &&
                                 slotIndex < mergeCfg.SkillGroup.Count && slotIndex < mergeCfg.SpriteSkillLv.Count &&
                                 mergeCfg.SkillGroup[slotIndex] > 0 && mergeCfg.SpriteSkillLv[slotIndex] > 0;
                int skillGroupId = validSlot ? mergeCfg.SkillGroup[slotIndex] : 0;
                int skillLevel = validSlot ? mergeCfg.SpriteSkillLv[slotIndex] : 0;
                string typeNameId = hasSlot ? _skillTypeNames[i] : string.Empty;
                var typeName = ConfigCenter.GetGlobalString(typeNameId);
                _skillCells[i].Refresh(skillSlot, typeName, skillGroupId, skillLevel);
            }

            Canvas.ForceUpdateCanvases();
            for (int i = 0; i < _skillCells.Length; i++)
            {
                if (_skillCells[i].gameObject.activeSelf)
                    LayoutRebuilder.ForceRebuildLayoutImmediate(_skillCells[i].CachedRectTransform);
            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_skillContentRtf);
            e_skillUscroll.verticalNormalizedPosition = 1f;
        }

        // 异步加载并显示英雄Spine预览
        private void LoadHeroPreview(string model)
        {
            if (string.IsNullOrEmpty(model))
            {
                Debug.LogError("英雄详情Spine模型名为空", this);
                return;
            }

            int generation = ++_heroPreviewGeneration;
            InstantiateGameObjectAsync(HeroPreviewPrefabPath, e_heroPreviewRtf, previewObject =>
            {
                if (previewObject == null)
                {
                    if (generation == _heroPreviewGeneration && !closed)
                        Debug.LogError($"英雄详情预览模板加载失败 Path={HeroPreviewPrefabPath}", this);
                    return;
                }
                if (generation != _heroPreviewGeneration || closed)
                {
                    ReleaseGameObject(previewObject);
                    return;
                }

                UISpineRoleObject spineObject = previewObject.GetComponent<UISpineRoleObject>();
                if (spineObject == null)
                {
                    ReleaseGameObject(previewObject);
                    Debug.LogError("英雄详情预览模板缺少UISpineRoleObject", this);
                    return;
                }

                _heroPreviewObject = previewObject;
                previewObject.transform.localScale = Vector3.one;
                spineObject.SetSpine($"Assets/GameRes/spines/hero/{model}/{model}_SkeletonData.asset", null);
            });
        }
        
        private void ClearHeroPreview()
        {
            _heroPreviewGeneration++;
            GameObject trackedPreviewObject = _heroPreviewObject;
            _heroPreviewObject = null;

            bool trackedPreviewReleased = false;
            if (e_heroPreviewRtf != null)
            {
                for (int i = e_heroPreviewRtf.childCount - 1; i >= 0; i--)
                {
                    GameObject childObject = e_heroPreviewRtf.GetChild(i).gameObject;
                    if (childObject != trackedPreviewObject && childObject.GetComponent<UISpineRoleObject>() == null)
                        continue;

                    trackedPreviewReleased |= childObject == trackedPreviewObject;
                    ReleaseGameObject(childObject);
                }
            }

            if (!trackedPreviewReleased && trackedPreviewObject != null)
                ReleaseGameObject(trackedPreviewObject);
        }
    }
}
