#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using System.Collections.Generic;
using System;

namespace Slot.Game
{
	public class CommonBottomPagesObj : CommonBottomPagesObjBase
	{
        private List<CommonBottomPagesObjTagObj> TagObjs;
        private Action<BottomPageTag> Action;
        private Action BackAction;
        private RectTransform tagNodeRtf;

        public override void Init()
        {
            base.Init();
            e_tagObj.gameObject.SetActive(false);
            TagObjs = new List<CommonBottomPagesObjTagObj>();
            AdaptUI();
        }

        private void AdaptUI()
        {
            float bottomeSafeWidth = GameUtils.GetSafeBottomInset();
            float w = e_contentRtf.sizeDelta.x;
            w -= bottomeSafeWidth * 0.5f;
            e_contentRtf.sizeDelta = new Vector2(w, e_contentRtf.sizeDelta.y);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_contentRtf);
        }

        public void SetBackCallback(Action backact)
        {
            BackAction = backact;
        }

        protected override void OnBackBtn()
        {
            BackAction?.Invoke();
        }


        public override void Refresh()
        {
        }

        public void SetAllTag(BottomPageTag[] allTag, BottomPageTag beginTag, Action<BottomPageTag> action, BottomPageTag selectTag)
        {
            Action = action;
            foreach (CommonBottomPagesObjTagObj tag in TagObjs)
            {
                GameObject.Destroy(tag.gameObject);
            }
            TagObjs.Clear();

            CommonBottomPagesObjTagObj selectTagObj = null;
            for (int i = 0; i < allTag.Length; i++)
            {
                var tag = allTag[i];
                var newTag = (CommonBottomPagesObjTagObj)GameObject.Instantiate(e_tagObj, e_contentRtf, false);
                newTag.transform.name = tag.ToString();
                TagObjs.Add(newTag);
                newTag.gameObject.SetActive(true);
                newTag.Init();
                newTag.SetBaseUI(baseUI);
                newTag.SetTag(tag, beginTag, RefreshSelectTag);
                if (selectTag == tag) selectTagObj = newTag;

            }
            LayoutRebuilder.ForceRebuildLayoutImmediate(transform.GetComponent<RectTransform>());
            if (selectTagObj == null) selectTagObj = TagObjs[0];
            selectTagObj.ClickTagBtn();
        }

        public CommonBottomPagesObjTagObj GetBottomTagObj(BottomPageTag tag)
        {
            var obj = TagObjs.Find(t => t.SelfTag == tag);
            return obj;
        }

        private void RefreshSelectTag(BottomPageTag clickTag)
        {
            Action?.Invoke(clickTag);
            for (int i = 0; i < TagObjs.Count; i++)
            {
                TagObjs[i].SetSelect(TagObjs[i].SelfTag == clickTag);
            }
        }
    }
}

#endif  // [disabled]
