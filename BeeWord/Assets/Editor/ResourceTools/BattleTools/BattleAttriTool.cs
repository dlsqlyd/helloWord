#if false  // [disabled] Config/Proto/Data 已删除，老工具脚本注解
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using BGame.Battle;
using Qd.Proto;
using Slot.Config;
using Slot.Data;
using Slot.Game;
using SP.Base;
using SP.Framework;
using UnityEditor; 
using UnityEngine;

public class BattleAttriTool  : EditorWindow
{
     public static void OpenWindow()
    {
        var window = GetWindow<BattleAttriTool>();
        window.titleContent = new GUIContent($"主角属性工具"); 
    }  
    private string attrval; 
    private int attrIndex;  
    private string []attrNames;
    private string attendantId;
    private List<SkillCfg> mainSkills = new List<SkillCfg>();
    private int setEntityId;
    private void UPAttrdata()
    {
         if(!Application.isPlaying || !BattleDataManager.IsInit)
        {
            attrNames = null;
            mainSkills.Clear();
            return;
        }
        EditorGUILayout.BeginVertical();
        try
        {
            InitData(); 
            AttrValue();  
            AttrChange(); 
            GoToTest();
            ShowAllEntity();
            ShowModeAttr();
            TestModeData();
        }
        catch (Exception)
        {  
        } 
        EditorGUILayout.EndVertical();
    }

    private void TestModeData()
    {
        EditorGUILayout.BeginVertical();
        GUILayout.Label("部分其他单元测试:");
        //if (GUILayout.Button("测试拉起装备"))
        //{
        //    foreach (NewEquipEntity newEquip in DataCenter.EquipData.AllEquipDic.Values)
        //    {
        //        EquipController.Instance.OpenEquipInfoUI(NewEquipInfoUIOpenType.ViewEquip, newEquip);
        //        break;
        //    }
        //}
        //if (GUILayout.Button("测试关闭装备"))
        //{
        //    string path = EquipController.NewEquipInfoUIPath;
        //    ManagerCenter.UiMgr.CloseUI(path);
        //}
        EditorGUILayout.EndHorizontal();
    }

    private int attrType = 0;
    private void ShowModeAttr()
    {
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if (!BattleUtils.IsLifeBodyEx(heroEntity))
            return;
        if (setEntityId != 0)
        {
            if (heroEntity.World.TryGetEntity(setEntityId, out EntityBase entity))
                heroEntity = entity;
        }
        BuffComponent buffComp = heroEntity.BuffComponent;
        EditorGUILayout.BeginVertical();
        GUILayout.Label("属性分模块详情:");
        //显示模块属性
        EditorGUILayout.BeginHorizontal();
        if (GUILayout.Button("基础模块"))
        {
            attrType = 1;
        }
        if (GUILayout.Button("Buff模块"))
        {
            attrType = 2;
        }
        if (GUILayout.Button("装备模块"))
        {
            attrType = 3;
        }
        if (GUILayout.Button("其他模块"))
        {
            attrType = 4;
        }
        if (GUILayout.Button("随从模块"))
        {
            attrType = 5;
        }
        if (GUILayout.Button("技能模块"))
        {
            attrType = 6;
        }
        GUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();
        AttrComponent attrComp = heroEntity.AttrComponent;
        StringBuilder stringBuilder = new StringBuilder();
        MapList<AttributeType, BGame.Battle.Attribute> attrs = null;
        switch (attrType)
        {
            case 1:
                attrs = attrComp.BaseAttrs;
                break;
            case 2:
                attrs = attrComp.BuffAttrs;
                break;
            case 3:
                break;
            case 4:
                break;
            case 5:
                break;
            case 6:
                attrs = attrComp.SkillsMapAttrs;
                break;
        }
        if (attrs != null)
        {
            foreach (AttributeType attrType in attrs.Keys)
            {
                var attrData = attrs[attrType];
                long val = attrData.GetValue();//BattleCalcUtils.GetAllAttrVal(attrComp.Entity, attrType);
                long baseVal = attrData.GetValue();//BattleCalcUtils.GetAttrVal(attrComp.Entity, attrType);
                float baseValPer = attrData.GetValue();//BattleCalcUtils.GetAllAttrPer(attrComp.Entity, attrType);
                float baseValAllPer = attrData.GetValue(); //BattleCalcUtils.GetAllAttrAllPer(attrComp.Entity, attrType);

                int id = ((int)(attrType)) * 10;
                int id1 = ((int)(attrType)) * 10 + 1;
                int id2 = ((int)(attrType)) * 10 + 2;
                int id3 = ((int)(attrType)) * 10 + 3;
                AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id);
                if (languageCfg == null)
                    continue;
                string idStr = languageCfg.AttribName;
                languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id1);
                if (languageCfg == null)
                    continue;
                string id1Str = languageCfg.AttribName;
                languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id2);
                if (languageCfg == null)
                    continue;
                string id2Str = languageCfg.AttribName;
                languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id3);
                if (languageCfg == null)
                    continue;
                string id3Str = languageCfg.AttribName;
                string data1 = $"{idStr}:{val},";
                string data2 = $"{id1Str}:{baseVal},";
                string data3 = $"{id2Str}:{baseValPer},";
                string data4 = $"{id3Str}:{baseValAllPer},";
                stringBuilder.Append($"{data1}\t\t\t\t\r{data2}\t\t\t\t\r{data3}\t\t\t\t\r{data4}\n");
            }
        }

        GUILayout.Label(stringBuilder.ToString());
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.EndVertical();
    } 
    
    private string functionId;
    private void GoToTest()
    {
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if (!BattleUtils.IsLifeBodyEx(heroEntity))
            return;
        GUILayout.Label("测试FunctionOpen跳转");
        EditorGUILayout.BeginHorizontal();
        functionId = GUILayout.TextField(functionId,GUILayout.Width(255));  
        if(GUILayout.Button("跳转"))
        {
            FunctionOpenController.Instance.OpenUI(int.Parse(functionId));
            Close();
        }
        EditorGUILayout.EndHorizontal();
        EditorGUILayout.BeginHorizontal();
        if(GUILayout.Button("扫描缺失的技能特效"))
        {
            var skills = ConfigCenter.SkillCfgColl.DataItems;
            for(int i=0;i<skills.Count;i++)
            {
                {
                    List<Fx> selfFxs = skills[i].FxSelf;
                    if(selfFxs != null)
                    {
                        for(int s = 0;s<selfFxs.Count;s++)
                        {
                            Fx fx = selfFxs[s];
                            if(string.IsNullOrEmpty(fx.FxName))
                                continue;
                            string path = string.Format("prefabs/battle_effect/{0}.prefab", fx.FxName);
                            try
                            {
                                ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                            }
                            catch(Exception e)
                            {
                                RELog.LogError(e.Message);
                            }
                        }
                    }
                }
                {
                    List<Fx> targetFxs = skills[i].FxTarget;
                    if(targetFxs != null)
                    {
                        for(int s = 0;s<targetFxs.Count;s++)
                        {
                            Fx fx = targetFxs[s];
                            string path = string.Format("prefabs/battle_effect/{0}.prefab", fx.FxName);
                            try
                            {
                                ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                            }
                            catch(Exception e)
                            {
                                RELog.LogError(e.Message);
                            }
                        }
                    }
                }
            }
        }
        if(GUILayout.Button("扫描缺失的怪物特效"))
        {
            var monsters = ConfigCenter.MonsterCfgColl.DataItems;
            foreach(var monster in monsters)
            {
                string path = string.Format("prefabs/battle_effect/{0}.prefab", monster.FxTarget);
                if(string.IsNullOrEmpty(monster.FxTarget))
                    continue;
                try
                {
                    ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                }
                catch(Exception e)
                {
                    RELog.LogError(e.Message);
                }
                path = string.Format("prefabs/battle_effect/{0}.prefab", monster.FxAttack);
                try
                {
                    ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                }
                catch(Exception e)
                {
                    RELog.LogError(e.Message);
                }
            }
        }
        if(GUILayout.Button("扫描缺失的随从特效"))
        {
            var partners = ConfigCenter.PartnerCfgColl.DataItems;
            foreach(var partner in partners)
            {
                if(string.IsNullOrEmpty(partner.FxTarget))
                    continue;
                string path = string.Format("prefabs/battle_effect/{0}.prefab", partner.FxTarget);
                try
                {
                    ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                }
                catch(Exception e)
                {
                    RELog.LogError(e.Message);
                }

                path = string.Format("prefabs/battle_effect/{0}.prefab", partner.FxAttack);
                try
                {
                    ManagerCenter.ResMgr.InstantiateAsync(path,(go)=>{}); 
                }
                catch(Exception e)
                {
                    RELog.LogError(e.Message);
                }
            }
        }
        EditorGUILayout.EndHorizontal();
    }

    private void ShowAllEntity()
    {
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if (!BattleUtils.IsLifeBodyEx(heroEntity))
            return;
        GUILayout.Label("显示所有在场的玩家和怪物");
        //EditorGUILayout.BeginHorizontal();
        int index = 0;
        int indexLimit = 5;
        int indexC = 0;
        for (int i = heroEntity.World.EntityList.Count - 1; i >= 0; i--)
        {
            EntityBase entity = heroEntity.World.EntityList[i];
            if (BattleUtils.IsOther(entity.CampComponent))
                continue;
            if (index % indexLimit == 0)
            {
                EditorGUILayout.BeginHorizontal();
                indexC++;
            }
            if (GUILayout.Button($"名字:{entity.name},配置ID:{entity.CampComponent.CfgId}"))
            {
                setEntityId = entity.ID;
            }
            index++;
            if (index >= indexLimit)
            { 
                index = 0;
                EditorGUILayout.EndHorizontal();
                indexC--;
            }
        }
        for (int i = 0; i < indexC; i++)
        {
            EditorGUILayout.EndHorizontal();
        }
        //EditorGUILayout.EndHorizontal();
    } 

    private void InitData()
    {
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if(heroEntity == null)
            return;
        if(attrNames == null)
        {
            List<string> values = new List<string>();
            for(int i =1;i<80;i++)
            {
                var langCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(i*10);
                if(langCfg != null)
                    values.Add(langCfg.AttribName);
                else
                    values.Add(i.ToString());
            }
            attrNames = values.ToArray();
        }
    }  


    /// <summary>
    /// 修改英雄身上的属性
    /// </summary>
    private void AttrChange()
    { 
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if (!BattleUtils.IsLifeBodyEx(heroEntity))
            return;
        if (setEntityId != 0)
        {
            if (heroEntity.World.TryGetEntity(setEntityId, out EntityBase entity))
                heroEntity = entity;
        }
        EditorGUILayout.BeginHorizontal();
        attrval = GUILayout.TextField(attrval,GUILayout.Width(255));
        attrIndex = EditorGUILayout.Popup(attrIndex,attrNames);
        if(GUILayout.Button("增加属性值"))
        {
            AttributeType attributeType = (AttributeType)attrIndex + 1;
            AttrComponent attrComp = heroEntity.AttrComponent;
            AttrManager.Instance.BaseModify(attrComp, attributeType, AttributeCalcType.Add, AttributeValueType.ValBase,long.Parse(attrval));
            attrComp.IsAttrDirty = true;
        }
        if(GUILayout.Button("增加属性百分比"))
        { 
            AttributeType attributeType = (AttributeType)attrIndex + 1;
            AttrComponent attrComp = heroEntity.AttrComponent;
            AttrManager.Instance.BaseModify(attrComp, attributeType, AttributeCalcType.Add, AttributeValueType.ValBasePer,long.Parse(attrval));
            attrComp.IsAttrDirty = true;
        }
        if(GUILayout.Button("增加HP和MP"))
        { 
            AttrComponent attrComp = heroEntity.AttrComponent;
            AttrManager.Instance.BaseModify(attrComp, AttributeType.Hp, AttributeCalcType.Add, AttributeValueType.ValBase,long.Parse(attrval));
            attrComp.IsAttrDirty = true;
        }
        if(GUILayout.Button("最大HP和MP"))
        { 
            LifeComponent lifeComp = heroEntity.LifeComponent;
            long maxHP = BattleCalcUtils.GetAllAttrVal(heroEntity, AttributeType.Hp );
            lifeComp.LifeHP = maxHP;
            lifeComp.LifeMaxHP = maxHP;
        }
        if(GUILayout.Button("英雄剩1滴血"))
        { 
            LifeComponent lifeComp = heroEntity.LifeComponent;
            lifeComp.LifeHP = 1;
        }
        if (GUILayout.Button("属性排序"))
        {
            AttrComponent attrComp = heroEntity.AttrComponent;
            attrComp.BaseAttrs.Keys.Sort((a, b) =>
            {
                return a - b;
            });
        }
        EditorGUILayout.EndHorizontal(); 
    }

    /// <summary>
    /// 刷新英雄身上的属性
    /// </summary>
    private void AttrValue()
    {
        EntityBase heroEntity = BattleDataManager.Instance.GetWorld().HeroEntity;
        if(!BattleUtils.IsLifeBodyEx(heroEntity))
            return;
        if(setEntityId != 0)
        {
            if (heroEntity.World.TryGetEntity(setEntityId, out EntityBase entity))
                heroEntity = entity;
        }
        GUILayout.Label($"{heroEntity.name}身上属性");
        EditorGUILayout.BeginHorizontal();
        AttrComponent attrComp = heroEntity.AttrComponent;
        StringBuilder stringBuilder = new StringBuilder();
        List<AttributeType> keyAttrs = attrComp.BaseAttrs.Keys.ToList();
        keyAttrs.Sort();
        foreach ( AttributeType attrType in keyAttrs)
        {
            long baseVal = BattleCalcUtils.GetAttrVal(attrComp.Entity,attrType);
            float baseValPer = BattleCalcUtils.GetAllAttrPer(attrComp.Entity,attrType);
            float baseValAllPer = BattleCalcUtils.GetAllAttrAllPer(attrComp.Entity,attrType);
            long val = 0;
            int id = ((int)(attrType)) * 10;
            int id1 = ((int)(attrType)) * 10 + 1;
            int id2 = ((int)(attrType)) * 10 + 2;
            int id3 = ((int)(attrType)) * 10 + 3;
            AttributesLanguageCfg languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id);
            if(languageCfg == null)
                continue;
            string idStr = $"({id})" + languageCfg.AttribName;
            languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id1);
            if(languageCfg == null)
                continue;
            string id1Str = $"({id1})" + languageCfg.AttribName; 
            languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id2);
            if(languageCfg == null)
                continue;
            string id2Str = $"({id2})" + languageCfg.AttribName;
            languageCfg = ConfigCenter.AttributesLanguageCfgColl.GetDataById(id3);
            if(languageCfg == null)
                continue;
            string id3Str = $"({id3})" + languageCfg.AttribName;
            //if(attrType == AttributeType.Hp || attrType == AttributeType.AdDmg || attrType == AttributeType.AdDr)
            {
                val = BattleCalcUtils.GetAllAttrVal(attrComp.Entity,attrType);
            } 
            
            string data1 = $"{idStr}:{val},";
            string data2 = $"{id1Str}:{baseVal},";
            string data3 = $"{id2Str}:{baseValPer},";
            string data4 = $"{id3Str}:{baseValAllPer},";
            stringBuilder.Append($"{data1}\t\t\t\t\r{data2}\t\t\t\t\r{data3}\t\t\t\t\r{data4}\n"); 
        }
        GUILayout.Label(stringBuilder.ToString());
        EditorGUILayout.EndHorizontal();   
        EditorGUILayout.BeginHorizontal(); 
        GUILayout.Label("当前英雄属性:");
        LifeComponent lifeComp = heroEntity.LifeComponent;
        GUILayout.Label("血量:"+lifeComp.LifeHP);
        GUILayout.Label("-----");
        GUILayout.Label("护盾:" + lifeComp.LifeShield);
        EditorGUILayout.EndHorizontal();   
    }

    private void Update()
    {
        Repaint();
    }

    private void OnGUI()
    { 
        UPAttrdata();
    }
}

#endif  // [disabled]
