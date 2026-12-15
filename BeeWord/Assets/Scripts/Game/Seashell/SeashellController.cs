using System.Collections;
using System.Collections.Generic;
using SP.Framework;
using UnityEngine;
using UnityEngine.Scripting;

public class SeashellController  : BaseController<SeashellController>
{
    [Preserve]
    public SeashellController() { }
    private const string uiPath = "prefabs/ui/seashell/seashell_ui.prefab";
    private const string uiSeasheeRewardPath = "prefabs/ui/seashell/seashell_reward_ui.prefab";
    public void Open()
    {
        ManagerCenter.UiMgr.OpenUI<SeashellUI>(uiPath);
    } 

    public void OpenSeashellReward(int id)
    {
        ManagerCenter.UiMgr.OpenUI<SeashellRewardUI>(uiSeasheeRewardPath,id);
    }
}
