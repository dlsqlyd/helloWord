using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using BGame.Battle.TrueSync;

namespace BGame.Battle.Client
{
    public class PrefabComponent : ComponentBase
    {
        public override bool IsClientComp => true;
        public string PrefabPath = "";
        // public GameObject ScGameObj;
        public BattleViewObject BattleObj; 
    }
}