using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Qd.Proto;
using Slot.Config;

namespace Slot.Game
{
	public class ToparenaHonorFlagObj : ToparenaHonorFlagObjBase
	{
        private int roleId;

        public override void Init()
        {
            base.Init();
            var btn = e_headCimg.GetComponent<UIClickEvent>();
            btn.AddClickListener(OnHeadClick);
        }

        public void Refresh(NormalRankInfo data)
        {
            roleId = data.RoleDigest.RoleId;

            e_nameTxt.text = data.RoleDigest.Name;
            e_guildTxt.text = data.RoleDigest.GuildName;
            e_serverTxt.text = $"S{data.RoleDigest.Sid}";

            int rank = data.Index;
            e_rankTxt.text = ToparenaController.Instance.GetRankName(rank);

            int headId = data.RoleDigest.Avatar;
            baseUI.SetCircleImageSprite(e_headCimg, GameConst.IconItemPath, ConfigCenter.HeadIconCfgColl.GetDataById(headId).HeadIcon);
        }

        private void OnHeadClick()
        {
            ToparenaController.Instance.SendTopArenaOtherDigest(roleId, false);
        }

    }
}
