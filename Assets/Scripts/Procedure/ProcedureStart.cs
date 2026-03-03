using GameFramework.DataTable;
using GameFramework.Event;
using GameFramework.Fsm;
using GameFramework.Procedure;
using System;
using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameFramework.Runtime;

public class ProcedureStart : ProcedureBase
{
    private GameObject m_canvas;
    private bool m_lsChangeProcedure = false;
    protected override void OnInit(IFsm<IProcedureManager> procedureOwner)
    {
        base.OnInit(procedureOwner);
        m_canvas = GameObject.Find("Canvas");
        Log.Debug("流程开始");
    }

    protected override void OnEnter(IFsm<IProcedureManager> procedureOwner)
    {
        base.OnEnter(procedureOwner);
        GameEntry.UI.OpenUIForm("Assets/Prefab/StartPanel.prefab", "Normal",this);
        //GameEntry.UI.OpenUIForm("Assets/UI/UITestForm.prefab", "Normal", this);
        Log.Debug("进入Start流程");

        //ChangeState<ProcedureInit>(procedureOwner);
    }

    protected override void OnUpdate(IFsm<IProcedureManager> procedureOwner, float elapseSeconds, float realElapseSeconds)
    {
        base.OnUpdate(procedureOwner, elapseSeconds, realElapseSeconds);

        if(m_lsChangeProcedure)
        {
            if (m_canvas != null)
            {
                m_canvas.SetActive(false);
            }
            ChangeState<ProcedureInit>(procedureOwner);
            SceneManager.LoadScene(1);
        }
    }

    public void ChangeProcedure()
    {
        m_lsChangeProcedure = true;
    }
}
