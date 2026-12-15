using UnityEngine;
using Slot.Data;
using Slot.Config;
using BGame.Battle.Client;
using System.Collections.Generic;
using UnityEngine.U2D;
using System;
namespace Slot.Game
{
	public class AdventureFormationObj : AdventureFormationObjBase
	{
        public List<FramesAnimation> NormalMonsterFrameAnims;
        public FramesAnimation EliteFrameAnim;


        private static readonly Comparison<Sprite> SpriteNameComparison = (a, b) => string.CompareOrdinal(a.name, b.name);

        public override void Init()
        {
            base.Init();
        }

        public override void Refresh()
        {
            e_wordTitleTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTips47);
            int curLevel = DataCenter.AdventureData.CurLevel;
            var cfg = ConfigCenter.MainChapterCfgColl.GetDataById(curLevel);
            // string featureStrId = cfg.BossFeature;
            // if (string.IsNullOrEmpty(featureStrId))
            // {
            //     e_wordTxt.text = ConfigCenter.GetGlobalString(GlobalLanguageId.ConfTalentTreeText25);
            // }
            // else
            // {
            //     e_wordTxt.text = ConfigCenter.GetGlobalString(cfg.BossFeature);
            // }

            e_bossSpineRtf.gameObject.SetActive(false);
            e_eliteRtf.gameObject.SetActive(false);
            e_monster1Rtf.gameObject.SetActive(false);
            e_monster2Rtf.gameObject.SetActive(false);

            bool haveElite = false;
            List<string> normalMonsters = new List<string>();
            // var monsterIds = cfg.ShowMonster;
            // for (int i = 0; i < monsterIds.Count; i++)
            // {
            //     int monsterId = monsterIds[i];
            //     var monsterCfg = ConfigCenter.MonsterCfgColl.GetDataById(monsterId);
            //     string strModel = monsterCfg.Model;
            //     if (monsterCfg.Qlt == (int)BGame.Battle.MONSTER_TYPE.Boss)
            //     {
            //         e_bossSpineRtf.gameObject.SetActive(true);
            //         RefreshBossSpine(strModel);
            //     }
            //     else if (monsterCfg.Qlt == (int)BGame.Battle.MONSTER_TYPE.Elite) // 精英怪
            //     {
            //         haveElite = true;
            //         e_eliteRtf.gameObject.SetActive(true);
            //         RefreshFrameAnimation(EliteFrameAnim, strModel);
            //     }
            //     else
            //     {
            //         normalMonsters.Add(strModel);
            //     }
            // }

            int normalMonsterCount = normalMonsters.Count;
            e_monster1Rtf.gameObject.SetActive(normalMonsterCount > 0);
            e_monster2Rtf.gameObject.SetActive(normalMonsterCount > 1);

            for (int i = 0; i < NormalMonsterFrameAnims.Count; i++)
            {
                var anim = NormalMonsterFrameAnims[i];
                if (i >= normalMonsterCount)
                {
                    anim.gameObject.SetActive(false);
                    continue;
                }

                var atlasName = normalMonsters[i];
                RefreshFrameAnimation(anim, atlasName);
            }

            float monsterPosY = haveElite ? 12f : 50f;
            e_monster1Rtf.anchoredPosition3D = new Vector3(e_monster1Rtf.anchoredPosition3D.x, monsterPosY, 0);
            e_monster2Rtf.anchoredPosition3D = new Vector3(e_monster2Rtf.anchoredPosition3D.x, monsterPosY, 0);
        }

        private void RefreshBossSpine(string model)
        {
            GameUtils.RemoveAllChildren(e_bossSpineRtf);
            baseUI.LoadAssetAsync<GameObject>(string.Format(GameConst.MonsterUISpinesPath, model), (obj) =>
            {
                if (obj == null) return;

                obj = Instantiate(obj, e_bossSpineRtf, false);
                obj.transform.localScale = Vector3.one;
                obj.transform.localPosition = Vector3.zero;
                obj.name = model;
            });
        }

        private void RefreshFrameAnimation(FramesAnimation frameAnim, string atlasName)
        {
            string atlasPath = $"monster/{atlasName}/{atlasName}_idle.spriteatlas";
            baseUI.LoadAssetAsync<SpriteAtlas>(atlasPath, (atlas) =>
            {
                int count = atlas.spriteCount;
                Sprite[] sprites = new Sprite[count];
                atlas.GetSprites(sprites);
                Array.Sort(sprites, SpriteNameComparison);
                List<Sprite> listSprites = new List<Sprite>(sprites);
                frameAnim.AnimPlay(listSprites, true);
                frameAnim.gameObject.SetActive(true);
            });
        }
    }
}
