using System;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using DHFramework;


namespace DH.UChat
{
    public class SubChannelGroupItemModel : ObservableObject
    {
        public SimpleCommand SelectCmd
        {
            get => selectCmd;
            set => Set(ref selectCmd, value);
        }

        public string Name
        {
            get => name;
            set => Set(ref name, value);
        }

        public bool Selected
        {
            get => selected;
            set => Set(ref selected, value);
        }

        public bool IsLastItem
        {
            get => isLastItem;
            set => Set(ref isLastItem, value);
        }
        
        public int GroupIndex { get; set; }
        
        public ObservableList<SubChannelItemModel> Channels => channels;
        
        private SimpleCommand selectCmd;
        private ObservableList<SubChannelItemModel> channels;
        private string name;
        private bool selected = false;
        private bool isLastItem = false;

        public SubChannelGroupItemModel(ChannelContentItemModel ownerChannel, int index)
        {
            GroupIndex = index;
            channels = new ObservableList<SubChannelItemModel>();
            
            SelectCmd = new SimpleCommand(() =>
            {
                ownerChannel.CurrentGroup = this;
                UChat.Instance.ChatAdapter.PlayClickSound();
            });
        }

        public bool TryAddChannelItem(SubChannelItemModel itemModel)
        {
            if (channels.Count >= UChatConfig.ChannelNumPerGroup)
            {
                return false;
            }
            
            channels.Add(itemModel);
            return true;
        }

        public void RefreshGroupName()
        {
            var channelGroupFormatKey = UChat.Instance.ChatAdapter.GetTipContent("ChannelGroupTab");
            var offsetIdx = (GroupIndex - 1) * UChatConfig.ChannelNumPerGroup;
            Name = DHUtility.Format(channelGroupFormatKey, offsetIdx + 1, offsetIdx + Channels.Count);
        }

        public void Release()
        {
            foreach (var item in channels)
            {
                item.Release();
            }
            
            channels.Clear();
        }
    }
}
