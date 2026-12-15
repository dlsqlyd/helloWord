using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using UnityEngine;

namespace BGame.Battle
{
    //初始化系统客户端基类
    public class InitSystemBase : SystemBase
    {
        public override void Init()
        {
            AddEntityCreaterLisnter();

            AddEntityCompAddLisenter();
        }

        public override void Dispose()
        {
            RemoveEntityCreaterLisnter();
            RemoveEntityCompAddLisenter();
        }

        public override void OnGameStart()
        {
            
        }

        public override void OnEntityCreate(EntityBase entity)
        {
          
        }

        public override void OnEntityCompAdd(EntityBase entity, int compIndex, ComponentBase component)
        {
            ////Debug.Log("OnEntityCompAdd " + compName);

            //if (compIndex == ComponentType.SelfComponent|| compIndex == ComponentType.TheirComponent)
            //{
            //    OnPlayerJoin(entity);
            //}
        }


        public virtual void OnPlayerJoin(EntityBase entity)
        {

        }
    }
}
