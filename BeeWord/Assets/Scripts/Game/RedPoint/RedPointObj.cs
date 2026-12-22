#if false  // [disabled] Config/Proto/Data 已删除，模板功能整体注解
using SP.Framework;
using UnityEngine;
#if BEEWORD_DH_ONLINE
using DH.Launch;
#endif
#if BEEWORD_DH_ONLINE
using DH.HotService;
#endif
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
#endif  // [disabled]
