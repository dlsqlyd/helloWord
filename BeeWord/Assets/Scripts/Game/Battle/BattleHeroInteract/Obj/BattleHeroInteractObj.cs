using BGame.Battle;
using BGame.Battle.Client;
using SP.Framework;
using UnityEngine;

namespace Slot.Game
{
	public class BattleHeroInteractObj : BattleHeroInteractObjBase
	{
        // 绑定的战斗英雄实体
        private EntityBase _entity;
        // 绑定实体ID 用于校验实体引用是否仍然有效
        private int _entityId;
        // 自身RectTransform 用于跟随英雄挂点
        private RectTransform _selfRtf;
        // 缓存的世界相机 用于把英雄挂点世界坐标转屏幕坐标
        private Camera _worldCamera;

        public override void Init()
        {
            base.Init();
            _selfRtf = transform as RectTransform;
            // 英雄头顶只保留详情入口 主动技能改由右侧状态格释放
            if (e_heroInteractCastSkillBtn != null)
            {
                e_heroInteractCastSkillBtn.RemoveClickListener();
                e_heroInteractCastSkillBtn.SetTouchEnable(false);
                e_heroInteractCastSkillBtn.gameObject.SetActive(false);
            }
            if (e_activeSkillImg != null)
                e_activeSkillImg.gameObject.SetActive(false);
        }

        // 绑定战斗英雄 传入null表示解绑
        public void SetEntity(EntityBase entity)
        {
            _entity = entity;
            _entityId = entity == null ? 0 : entity.ID;
            RefreshInteract();
        }

        public override void Clear()
        {
            SetEntity(null);
            base.Clear();
        }

        // 自己监听战斗内每帧刷新 由顶栏在创建和回收时成对调用
        public override void InitEventListener()
        {
            GameEvent.BattleContainer.AddListener(BattleEventType.UILateUpdate, RefreshInteract);
        }

        public override void RemoveEventListener()
        {
            GameEvent.BattleContainer.RemoveListener(BattleEventType.UILateUpdate, RefreshInteract);
        }

        protected override void OnHeroInteractDetailBtn()
        {
            if (!TryGetClickableHero(out CampComponent campComponent, out HeroComponent heroComponent))
                return;

            int heroMergeId = campComponent.CfgId * 100 + heroComponent.Quality;
            BattleUIController.Instance.OpenBattleHeroDetailUI(heroMergeId, heroComponent.Star, _entity);
        }

        // 同步详情入口位置 英雄不可交互时先把自己收起来
        private void RefreshInteract()
        {
            if (!TryGetClickableHero(out _, out _))
            {
                SetObjActive(false);
                return;
            }

            SetObjActive(true);
            SyncPosition();
        }

        // 把英雄挂点的世界坐标转成父节点下的UGUI局部坐标 实现交互UI跟随
        private void SyncPosition()
        {
            if (_entity == null || _selfRtf == null)
                return;

            PrefabComponent prefabComp = _entity.PrefabComponent;
            if (prefabComp == null || prefabComp.BattleObj == null || prefabComp.BattleObj.hpTr == null)
                return;

            RectTransform parentRtf = _selfRtf.parent as RectTransform;
            if (parentRtf == null)
                return;

            // 战斗相机在一局内不变 缓存一次避免每帧访问Camera.main
            if (_worldCamera == null)
                _worldCamera = Camera.main;
            if (_worldCamera == null)
                return;

            Vector3 screenPos = _worldCamera.WorldToScreenPoint(prefabComp.BattleObj.hpTr.position);
            // 英雄走到相机背后时屏幕坐标会翻转 这一帧不更新位置
            if (screenPos.z < 0f)
                return;

            if (RectTransformUtility.ScreenPointToLocalPointInRectangle(parentRtf, screenPos, ManagerCenter.UiMgr.uiCamera, out Vector2 localPos))
                _selfRtf.localPosition = localPos;
        }

        private bool TryGetClickableHero(out CampComponent campComponent, out HeroComponent heroComponent)
        {
            campComponent = null;
            heroComponent = null;
            EntityWorld currentWorld = BattleDataManager.Instance.GetWorld();
            if (currentWorld == null || _entity == null ||
                !currentWorld.TryGetEntity(_entityId, out EntityBase currentEntity) ||
                !ReferenceEquals(currentEntity, _entity))
                return false;

            campComponent = _entity.CampComponent;
            heroComponent = _entity.HeroComponent;
            return campComponent != null && heroComponent != null &&
                   campComponent.CampType == CAMP_TYPE.CampAttack && !campComponent.IsCopy &&
                   BattleUtils.IsHero(campComponent) && BattleUtils.IsLifeBodyEx(_entity);
        }
	}
}
