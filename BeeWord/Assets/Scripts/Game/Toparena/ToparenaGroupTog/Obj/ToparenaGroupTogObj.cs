using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using System;
using Slot.Config;
using Slot.Data;

namespace Slot.Game
{
	public class ToparenaGroupTogObj : ToparenaGroupTogObjBase
	{
        private Action<bool> onValuechanged;

        public int Group { get; private set; }

        private Toggle toggle;

        public override void Init()
        {
            base.Init();
            toggle = GetComponent<Toggle>();
            toggle.onValueChanged.AddListener(OnValueChaned);
        }

        public override void Refresh()
        {
            // e_tabTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.TopArena_Tips_15, Group);
            RefreshSelfMark();
        }

        public void SetData(int group)
        {
            Group = group;
        }

        public void AddValueChangedListener(Action<bool> callback)
        {
            onValuechanged = callback;
        }

        public void IsOn(bool isOn)
        {
            toggle.isOn = isOn;
        }

        private void OnValueChaned(bool isOn)
        {
            onValuechanged?.Invoke(isOn);
            RefreshSelfMark();
        }

        private void RefreshSelfMark()
        {
            e_selfMarkGo.SetActive(Group == DataCenter.ToparenaData.GroupId && !toggle.isOn);
        }

    }
}
