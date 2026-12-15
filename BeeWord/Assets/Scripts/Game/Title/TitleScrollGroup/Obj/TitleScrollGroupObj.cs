using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using Slot.Data;

namespace Slot.Game
{
	public class TitleScrollGroupObj : TitleScrollGroupObjBase
	{
        public TitleScrollItemObj TitleItemObj;
        private RectTransform rectTran;
        private List<TitleScrollItemObj> itemObjs;
        private List<TitleMainCfg> titleCfgs;
        private int builtItemCount;
        private int newTitleId;

        public bool IsBuildCompleted => titleCfgs == null || builtItemCount >= titleCfgs.Count;
        public int TotalItemCount => titleCfgs == null ? 0 : titleCfgs.Count;

        public override void Init()
        {
            base.Init();
            TitleItemObj.SetBaseUI(baseUI);
            TitleItemObj.Init();
            TitleItemObj.gameObject.SetActive(false);
            rectTran = GetComponent<RectTransform>();
            itemObjs = new List<TitleScrollItemObj>();
            itemObjs.Add(TitleItemObj);
        }

        public void PrepareRefresh(int titleType, List<TitleMainCfg> cfgs, int newTitleId)
        {
            e_scrollTitleTxt.text = ConfigCenter.GetGlobalString(titleType == 1 ? GlobalLanguageId.ConfTitle3 : GlobalLanguageId.ConfTitle4);
            titleCfgs = cfgs;
            this.newTitleId = newTitleId;
            builtItemCount = 0;
            for (int i = 0; i < itemObjs.Count; i++)
            {
                itemObjs[i].gameObject.SetActive(false);
            }
        }

        public int BuildNextBatch(int batchCount, ref Transform locateTitleTran)
        {
            if (titleCfgs == null || batchCount <= 0)
            {
                return 0;
            }

            int createdCount = 0;
            while (builtItemCount < titleCfgs.Count && createdCount < batchCount)
            {
                TitleMainCfg cfg = titleCfgs[builtItemCount];
                TitleScrollItemObj obj = GetItemObj(builtItemCount);
                int id = cfg.Id;

                bool isFold = newTitleId <= 0 || id != newTitleId;

                if (!isFold)
                {
                    locateTitleTran = obj.transform;
                }

                obj.gameObject.SetActive(true);
                obj.Refresh(cfg, isFold, false);
                builtItemCount++;
                createdCount++;
            }

            if (createdCount > 0)
            {
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
            }

            return createdCount;
        }

        private TitleScrollItemObj GetItemObj(int index)
        {
            if (index < itemObjs.Count)
            {
                return itemObjs[index];
            }

            var cloneObj = CloneItemObj();
            itemObjs.Add(cloneObj);
            return cloneObj;
        }

        private TitleScrollItemObj CloneItemObj()
        {
            var cloneObj = GameObject.Instantiate<TitleScrollItemObj>(TitleItemObj);
            cloneObj.transform.SetParent(rectTran);
            cloneObj.transform.localPosition = Vector3.zero;
            cloneObj.transform.localScale = Vector3.one;
            cloneObj.SetBaseUI(baseUI);
            cloneObj.Init();
            return cloneObj;
        }

        public bool RefreshTitleItemWearState(int titleId, int wearTitleId)
        {
            int refreshCount = Mathf.Min(builtItemCount, itemObjs.Count);
            for (int i = 0; i < refreshCount; i++)
            {
                TitleScrollItemObj itemObj = itemObjs[i];
                if (itemObj == null || !itemObj.gameObject.activeSelf || itemObj.TitleId != titleId)
                {
                    continue;
                }

                itemObj.RefreshWearState(wearTitleId);
                LayoutRebuilder.ForceRebuildLayoutImmediate(rectTran);
                return true;
            }

            return false;
        }

        public void UpdateTime()
        {
            if (!gameObject.activeSelf || builtItemCount <= 0)
            {
                return;
            }

            int refreshCount = Mathf.Min(builtItemCount, itemObjs.Count);
            for (int i = 0; i < refreshCount; i++)
            {
                TitleScrollItemObj itemObj = itemObjs[i];
                if (itemObj == null || !itemObj.gameObject.activeSelf)
                {
                    continue;
                }

                itemObj.UpdateTime();
            }
        }
    }
}
