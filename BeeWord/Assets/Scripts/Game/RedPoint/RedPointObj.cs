using SP.Framework;
using UnityEngine;
using DH.Launch;
using DH.HotService;
using Slot.Data;
using System.Threading;

namespace Slot.Game
{
    public class RedPointObj : PointObj
    {
        
        
        public void Awake()
        {
            redPointType = RedPointType.Red;
            pointRes = "prefabs/ui/common/Point/redPoint.prefab";
            Init();
        }

        protected virtual void Init()
        { 
        }

        protected override void OnPointRefresh(RedPointData redPointData)
        {
            // RELog.Log("===RedPointObj=OnPointRefresh=" + redPointData.ListenerId);
        }
    }
}