using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityGameFramework.Runtime;

public class ProcedureWork : ProcedureBase
{
    public delegate void EventHandler();
    public static event EventHandler FinishOrderInit;
    private bool isfinish=false;
    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
        /*base.OnEnter(procedureOwner);
        DataTableBase dataTableBase = (DataTableBase)GameEntry.DataTable.CreateDataTable<TakeOutOrder>();
        string filePath = Application.dataPath + "/StreamingAssets/OrderAttribute.txt";
        dataTableBase.ReadData(filePath, this);*/
    }



    private void OnLoadOrderSucc(object sender, GameEventArgs e)
    {
        Log.Debug("进入ordersucc");
        LoadDataTableSuccessEventArgs ne = (LoadDataTableSuccessEventArgs)e;
        if (ne.UserData == this)//检测进入的事件是否是该文本所指定的
        {
            FinishOrderInit?.Invoke();
            isfinish = true;
        }
    }

    
    protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
    {
        GameEntry.Event.Unsubscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadOrderSucc);
        base.OnLeave(procedureOwner, isShutdown);
    }

}
