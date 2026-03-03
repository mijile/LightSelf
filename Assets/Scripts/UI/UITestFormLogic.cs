using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class UITestFormLogic : UIFormLogic
{
    [SerializeField]
    private Button m_BtnChange;
    public ProcedureStart m_ProcedureStart;

    protected override void OnInit(object userData)
    {
        Log.Debug("按钮开始初始化");
        base.OnInit(userData);

        m_ProcedureStart = (ProcedureStart) userData;

        m_BtnChange.onClick.AddListener(OnChangeClick);
        Log.Debug("按钮初始化完成");
    }


    public void OnChangeClick()
    {
        m_ProcedureStart.ChangeProcedure();
        Log.Debug("收到Ui按钮点击");
    }
}
