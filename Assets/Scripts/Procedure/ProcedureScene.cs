using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityGameFramework.Runtime;
using static GameFramework.Utility;

public class ProcedureScene : ProcedureBase
{
    public delegate void EventHandler();
    public static event EventHandler FinishTextInit;
    public bool textOver=false;
    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
        base.OnEnter(procedureOwner);
        Log.Debug("进入Scene流程");

        /*GameEntry.Event.Subscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadPlotTextSucc);
        DataTableBase dataTableBase = (DataTableBase)GameEntry.DataTable.CreateDataTable<TestText1>();
        string filePath;

#if UNITY_EDITOR
        filePath = Application.dataPath + "/StreamingAssets/Text.txt";
#else
    filePath = Application.streamingAssetsPath + "/Text.txt";
#endif
        dataTableBase.ReadData(filePath, this);
        //GameEntry.UI.OpenUIForm("Assets/Prefab/Text/TextPanel.prefab", "Text", this);
        //传入的this用于在succ方法中确定传入的事件*/

        //ChangeState<ProcedureInit>(procedureOwner);
    }

    protected override void OnUpdate(IFsm<IProcedureManager> procedureOwner, float elapseSeconds, float realElapseSeconds)
    {
        base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);
        if(textOver) {
            ChangeState<ProcedureScene2>(procedureOwner);
        }
        
    }
    private void OnLoadPlotTextSucc(object sender, GameEventArgs e)
    {
        LoadDataTableSuccessEventArgs ne = (LoadDataTableSuccessEventArgs)e;
        if (ne.UserData == this && !textOver)//检测进入的事件是否是该文本所指定的
        {
            FinishTextInit?.Invoke();
            textOver = true;
            
        }
    }

    protected override void OnLeave(IFsm<IProcedureManager> procedureOwner, bool isShutdown)
    {
        GameEntry.Event.Unsubscribe(LoadDataTableSuccessEventArgs.EventId, OnLoadPlotTextSucc);
        base.OnLeave(procedureOwner, isShutdown);

    }
}
