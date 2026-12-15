using System.Collections;
using System.Collections.Generic;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;

namespace DH.UChat
{
    public class ReportPlayerItemModel : ObservableObject
    {
        public bool Selected
        {
            get => selected;
            set => Set(ref selected, value);
        }
        
        public string KeyWords
        {
            get => keyWords;
            set => Set(ref keyWords, value);
        }
        
        public int Type
        {
            get => type;
            set => Set(ref type, value);
        }
        
        public SimpleCommand SelectCmd
        {
            get => selectCmd;
            set => Set(ref selectCmd, value);
        }
        
        private string keyWords;
        private int type;
        private bool selected;
        private SimpleCommand selectCmd;
        private ReportPlayerViewModel ownerVm;
        
        public ReportPlayerItemModel(ReportPlayerViewModel ownerVm, string keyWords, int type)
        {
            this.ownerVm = ownerVm;
            KeyWords = keyWords;
            Type = type;

            SelectCmd = new SimpleCommand(() =>
            {
                ownerVm.OnSelectReportItem(this);
                SetSelectedState(true);
            });
        }

        public void SetSelectedState(bool isSelected)
        {
            Selected = isSelected;
        }
    }
}
