using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class ProcedureInit : ProcedureBase
{
    protected override void OnInit(IFsm<IProcedureManager> procedureOwner)
    {
        base.OnInit(procedureOwner);

        Log.Debug("进入初始化流程");

       
        //实体无需拖拽挂载，可以直接生成  .  第三项的分组与UI的分组原理一致
    }

    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
        base.OnEnter(procedureOwner);

       /* GameEntry.Event.Subscribe(ShowEntitySuccessEventArgs.EventId, OnShowEntitySucc);

        GameEntry.Entity.ShowEntity<CubeEntityLogic>(1, "Assets/Prefab/Cube.prefab", "Prefabs",this);
        //show完后不能立马获取实体，因为是异步的。*/
    }

   /* private void OnShowEntitySucc(object sender, GameEventArgs e)
    {
        ShowEntitySuccessEventArgs ne = (ShowEntitySuccessEventArgs)e;
        if(ne.UserData == this)
        {
            Log.Debug("成功生成实体");
        }
    }*/

    protected override void OnDestroy(IFsm<IProcedureManager> procedureOwner)
    {
        //GameEntry.Event.Unsubscribe(ShowEntitySuccessEventArgs.EventId, OnShowEntitySucc);
        //有注册就有取消
        base.OnDestroy(procedureOwner);
    }
}
