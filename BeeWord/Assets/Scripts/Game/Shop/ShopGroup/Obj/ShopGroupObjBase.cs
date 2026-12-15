//自动生成Base脚本
using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
namespace Slot.Game
{
	public class ShopGroupObjBase : UIObject
	{
		public UIClickEvent e_normalBtn; //root/center_node/btn_node/e_normal_btn
		public TextMeshProUGUI e_normalBtnNormalTxt; //root/center_node/btn_node/e_normal_btn/normal_node/e_normal_btn_normal_txt
		public TextMeshProUGUI e_normalBtnLightTxt; //root/center_node/btn_node/e_normal_btn/selected_node/e_normal_btn_light_txt
		public UIClickEvent e_guildBtn; //root/center_node/btn_node/e_guild_btn
		public TextMeshProUGUI e_guildBtnNormalTxt; //root/center_node/btn_node/e_guild_btn/normal_node/e_guild_btn_normal_txt
		public TextMeshProUGUI e_guildBtnLightTxt; //root/center_node/btn_node/e_guild_btn/selected_node/e_guild_btn_light_txt
		public UIClickEvent e_bossBtn; //root/center_node/btn_node/e_boss_btn
		public TextMeshProUGUI e_bossBtnNormalTxt; //root/center_node/btn_node/e_boss_btn/normal_node/e_boss_btn_normal_txt
		public TextMeshProUGUI e_bossBtnLightTxt; //root/center_node/btn_node/e_boss_btn/selected_node/e_boss_btn_light_txt
		public override void Init()
		{
			e_normalBtn.AddClickListener(OnNormalBtn);
			e_guildBtn.AddClickListener(OnGuildBtn);
			e_bossBtn.AddClickListener(OnBossBtn);
		}
		protected virtual void OnNormalBtn()
		{
		}
		protected virtual void OnGuildBtn()
		{
		}
		protected virtual void OnBossBtn()
		{
		}
		public override void Refresh()
		{
		}

	}
}
