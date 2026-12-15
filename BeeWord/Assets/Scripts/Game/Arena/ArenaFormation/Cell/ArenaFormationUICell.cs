using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Data;
using System;

namespace Slot.Game
{
    public class ArenaFormationUICell : ArenaFormationUICellBase
    {
        public SkillMainUISkillObj SkillObj;
        private SkillEntity skillEntity;
        private Action<ArenaFormationUICell> clickCallBack;
        public override void Init()
        {
            base.Init();
            SkillObj.SetBaseUI(baseUI);
            SkillObj.Init();
            e_btn.AddLongClickListener(OnLongClickBtn);
            e_btn.AddClickListener(OnClickBtn);
        }

        public void InitBtnClickListener(Action<ArenaFormationUICell> callback)
        {
            clickCallBack = callback;
        }

        public void Refresh(SkillEntity skill, bool selected)
        {
            skillEntity = skill;
            SkillObj.RefreshContent(skill);
            SkillObj.ShowPreView(false);
            Select(selected);
        }

        public void Select(bool select)
        {
            e_selectedGo.SetActive(select);
            SkillObj.ShowGrey(select);
        }

        private void OnClickBtn()
        {
            //if (isLongClick) return;
            clickCallBack?.Invoke(this);
        }

        private void OnLongClickBtn()
        {
            SkillController.Instance.OpenSkillInfoUI(skillEntity, null, null, true);
        }

    }
}
