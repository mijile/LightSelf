using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityGameFramework.Runtime;

public class ProcedureScene2 : ProcedureBase
{
    public delegate void EventHandler();
    public static event EventHandler FinishDiaryInit;
    public bool diaryOver = false;

    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
        /*base.OnEnter(procedureOwner);
        Log.Debug("进入Scene2流程");
        GameEntry.Event.Subscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadDiarySucc);
        DataTableBase dataTableBase2 = (DataTableBase)GameEntry.DataTable.CreateDataTable<DiaryPage>();
        string filePath = Application.dataPath + "/StreamingAssets/OldDiary.txt";
        dataTableBase2.ReadData(filePath, this);*/

        //传入的this用于在succ方法中确定传入的事件
    }
    protected override void OnUpdate(IFsm<IProcedureManager> procedureOwner, float elapseSeconds, float realElapseSeconds)
    {
        base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
        if (diaryOver)
        {
            ChangeState<ProcedureState>(procedureOwner);
        }

    }
    private void OnLoadDiarySucc(object sender, GameEventArgs e)
    {
        LoadDataTableSuccessEventArgs ne = (LoadDataTableSuccessEventArgs)e;
        if (ne.UserData == this && !diaryOver)//检测进入的事件是否是该文本所指定的
        {
            FinishDiaryInit?.Invoke();
            diaryOver = true;
        }
    }

    protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
    {
        GameEntry.Event.Unsubscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadDiarySucc);
        base.OnLeave(procedureOwner, isShutdown);
    }
}
