using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityGameFramework.Runtime;

public class ProcedureState : ProcedureBase
{
    public bool stateOver=false;
    public delegate void EventHandler();
    public static event EventHandler FinishPlayerInit;
    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
       /* base.OnEnter(procedureOwner);
        GameEntry.Event.Subscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadPlayerSucc);
        DataTableBase dataTableBase2 = (DataTableBase)GameEntry.DataTable.CreateDataTable<PlayerState>();
        string filePath = Application.dataPath + "/StreamingAssets/State.txt";
        dataTableBase2.ReadData(filePath, this);*/
    }

    protected override void OnUpdate(IFsm<IProcedureManager> procedureOwner, float elapseSeconds, float realElapseSeconds)
    {
        base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
        if (stateOver)
        {
            ChangeState<ProcedureWork>(procedureOwner);
        }

    }

    private void OnLoadPlayerSucc(object sender, GameEventArgs e)
    {
        Log.Debug("进入Playersucc");
        LoadDataTableSuccessEventArgs ne = (LoadDataTableSuccessEventArgs)e;
        if (ne.UserData == this)//检测进入的事件是否是该文本所指定的
        {
            Log.Debug("加载状态判定成功");

            FinishPlayerInit?.Invoke();
            stateOver = true;
        }
    }
    protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
    {
        base.OnLeave(procedureOwner, isShutdown);
        GameEntry.Event.Unsubscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadPlayerSucc);
    }
}
