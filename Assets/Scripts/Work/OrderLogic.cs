using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class OrderLogic : MonoBehaviour
{
    public TakeOutOrder tOO;
    public RecordPanelLogic recordPanelLogic;
    private bool isLocked = false;
    [SerializeField]
    private Button buttonSelf;
    [SerializeField]
    private Button buttonCancel;
    public void OnButtonClick()
    {
        if (!isLocked && RecordPanelLogic.numOfOrder <=1)
        {
            isLocked = true;
            buttonSelf.interactable = false;
            recordPanelLogic.AddOrder(tOO);
        }
    }

    public void CancelOrder()
    {   
        if(isLocked) {
            isLocked = false;
            buttonSelf.interactable = true;
            recordPanelLogic.DeleteOrder(tOO);
        }
        
    }

    public void RefreshMessenge()
    {
        buttonSelf.interactable = true;
        isLocked=false;
    }
}
