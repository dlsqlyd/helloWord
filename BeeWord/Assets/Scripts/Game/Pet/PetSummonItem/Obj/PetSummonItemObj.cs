using UnityEngine;
using UnityEngine.UI;
using SP.Framework;
using TMPro;
using Slot.Config;
using Slot.Data;
using System.Collections.Generic;
namespace Slot.Game
{
	public class PetSummonItemObj : PetSummonItemObjBase
	{
        private string _spineModel;
        private GameObject _heroSpine;
        private PartnerSummonCfg summonCfg;
        private int index;
        private Dictionary<string, bool> loadEffected = new Dictionary<string, bool>();
        public void SetData(int id,int index)
        {
            this.index = index;
            summonCfg = ConfigCenter.PartnerSummonCfgColl.GetDataById(id);
            Reward reward = summonCfg.Reward[0];
            RefreshSpine(reward.Id);
            e_summonNumTxt.text = "x" + reward.Count;
            PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(reward.Id);
            GameUtils.SetTmpTextQltColor(e_summonNameTxt, partnerCfg.Qlt);
            GameUtils.SetGrey(e_summonBtn.GetComponent<Image>(), false);
            GameUtils.SetGreyText(e_summonTxt, false);
            //
            bool isSummon = DataCenter.PetData.IsSummonPet(index);
            e_summinIconImg.gameObject.SetActive(!isSummon);
            if (isSummon)
            {
                e_summonTxt.text = ConfigCenter.GetGlobalString("ConfPartnerText56");
                GameUtils.SetGrey(e_summonBtn.GetComponent<Image>(), true);
                GameUtils.SetGreyText(e_summonTxt, true);
            }
            else
            {
                Consume consume = summonCfg.Cost[0];
                ItemCfg itemCfg = ConfigCenter.ItemCfgColl.GetDataById(consume.Id);
                baseUI.SetImageSprite(e_summinIconImg, GameConst.IconItemPath, itemCfg.Icon);
                ///
                long num = DataCenter.BagData.GetItemNum(consume.Id);
                if (num >= consume.Count)
                {
                    e_summonTxt.text = $"<color={GameConst.Green3Golor}>{GameUtils.Num2Str(consume.Count)}</color>";
                }
                else
                {
                    e_summonTxt.text = $"<color={GameConst.Red1Color}>{GameUtils.Num2Str(consume.Count)}</color>";
                } 
            }
            //
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_summonNumTxt.rectTransform);
            LayoutRebuilder.ForceRebuildLayoutImmediate(e_summonTxt.rectTransform);
        }

        protected override void OnSummonBtn()
        {
            Consume consume = summonCfg.Cost[0];
            long num = DataCenter.BagData.GetItemNum(consume.Id);
            if(num < consume.Count)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfSkill20"));
                return;
            }
            bool isSummon = DataCenter.PetData.IsSummonPet(this.index);
            if (isSummon)
            {
                ManagerCenter.UiMgr.ShowToast(ConfigCenter.GetGlobalString("ConfPartnerText57"));
            }
            else
            {
                PetController.Instance.SendReqGaChaPet(summonCfg.Id, index);
            }
        }

        private void RefreshSpine(int id)
        {
            PartnerCfg partnerCfg = ConfigCenter.PartnerCfgColl.GetDataById(id);
            string model = partnerCfg.Model;
            if (string.Equals(model, _spineModel))
            {
                return;
            }
            GetQltEffect(partnerCfg.Qlt);
            string path = $"prefabs/model/ui_partner/{model}.prefab";
            baseUI.LoadAssetAsync<GameObject>(path, (obj) =>
            {
                if (_heroSpine != null)
                {
                    GameObject.Destroy(_heroSpine);
                    _heroSpine = null;
                }
                _spineModel = model;
                if (e_petRtf == null)
                {
                    ManagerCenter.ResMgr.Release(obj);
                    return;
                }
                _heroSpine = GameObject.Instantiate(obj, e_petRtf, false);
                if (_heroSpine.transform is RectTransform rectTransform)
                {
                    rectTransform.anchoredPosition3D = Vector2.zero;
                    rectTransform.localScale = Vector3.one;
                }
                Transform outline = _heroSpine.transform.Find("outline");
                if (outline != null)
                {
                    outline.SetActive(true);
                    RenderExistingMeshGraphic renderer = outline.GetComponent<RenderExistingMeshGraphic>();
                    ColorUtility.TryParseHtmlString(GameUtils.GetQltColor(partnerCfg.Qlt), out Color color);
                    // foreach (var rep in renderer.replacementMaterials)
                    // {
                        renderer.replacementMaterial.SetColor("_OutlineColor", color);

                    // }
                }
            });
        }

        protected override void OnLickBtn()
        {
            Reward reward = summonCfg.Reward[0];
            RoleInfoController.Instance.OpenActPetDetailUI(reward.Id);
        }

        private void GetQltEffect(int qlt)
        {
            string effectPath = $"prefabs/ui_effect/pet/ui_pet_summon_effect_{qlt}.prefab";
            if (e_effectRtf == null || baseUI == null)
                return;
            if (e_effectRtf.childCount > 0)
            {
                e_effectRtf.SetShowChild(false);
                bool haveEffect = false;
                for (int i = 0; i < e_effectRtf.childCount; i++)
                {
                    Transform tr = e_effectRtf.GetChild(i);
                    if (tr.name == effectPath)
                    {
                        tr.SetActive(true);
                        haveEffect = true;
                        UIEffect uIEffect = tr.GetComponent<UIEffect>();
                        uIEffect.SetSortingOrderByObj(this.baseUI.BaseCanvas.sortingOrder);
                        break;
                    }
                }
                //已经加载
                if (haveEffect)
                    return;
            }
            if (loadEffected.ContainsKey(effectPath))
                return;
            baseUI.LoadAssetAsync<GameObject>(effectPath, (go) =>
            {
                if (go == null || e_effectRtf == null)
                {
                    baseUI.ReleaseGameObject(go);
                    return;
                }
                GameObject gameObj = GameObject.Instantiate(go, e_effectRtf);
                gameObj.name = effectPath;
                UIEffect uIEffect = gameObj.GetComponent<UIEffect>();
                uIEffect.SetSortingOrderByObj(baseUI.BaseCanvas.sortingOrder);
            });
            loadEffected.Add(effectPath, true);
        }
    }
}
