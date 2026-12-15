using System.Collections;
using System.Collections.Generic;
using DH.UIFramework.Commands;
using DH.UIFramework.Observables;
using UChat;
using UnityEngine;


namespace DH.UChat
{
    public class SubChannelItemModel : ObservableObject
    {
        public SubsChannelInfo ChannelData
        {
            get => channelData;
            set => Set(ref channelData, value);
        }
        public SimpleCommand SelectCmd
        {
            get => selectCmd;
            set => Set(ref selectCmd, value);
        }

        public bool Selected
        {
            get => selected;
            set => Set(ref selected, value);
        }

        public string Name
        {
            get => name;
            set => Set(ref name, value);
        }

        private SubsChannelInfo channelData;
        private SimpleCommand selectCmd;
        private ChannelContentItemModel ownerChannel;
        private bool selected = false;
        private string name;

        public SubChannelItemModel()
        {
            
        }
        
        public SubChannelItemModel(ChannelContentItemModel ownerChannel, SubsChannelInfo channelInfo)
        {
            ChannelData = channelInfo;
            this.ownerChannel = ownerChannel;
            SelectCmd = new SimpleCommand(OnSelected);
        }

        public void RefreshSelectedState(SubChannelGroupItemModel ownerGroup, SubsChannelInfo channelInfo)
        {
            if (ownerChannel.CurrentChannelId.Equals(channelInfo.ChannelID))
            {
                ownerChannel.CurrentGroup = ownerGroup;
                ownerChannel.CurrentSubChannel = this;
                ownerChannel.CurrentChannelIndex = channelInfo.ChannelIndex;
                ownerChannel.CurrentChannelIndex = channelInfo.ChannelIndex;
            }
        }
        
        public void Release()
        {
            
        }

        private void OnSelected()
        {
            if (Selected)
            {
                return;
            }
            
            ownerChannel.CurrentSubChannel = this;
            ownerChannel.ChangeChannel(ChannelData);
            UChat.Instance.ChatAdapter.PlayClickSound();
        }
    }
}
