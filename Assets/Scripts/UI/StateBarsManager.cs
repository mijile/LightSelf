using GameFramework.DataTable;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Runtime.InteropServices;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class StateBarsManager : MonoBehaviour
{
    [SerializeField]
    //hp,Time,Profit ->
    private Image[] stateBars;
    [SerializeField]
    private TextMeshProUGUI[] texts;
    public Load load;
    public static PlayerState state;
    public OrderManager orderManager;
    private List<int> maxValues = new List<int>();
    public GameObject workPanel;
    public WorkPanelLogic workPanelLogic;
    public RecordPanelLogic recordPanelLogic;
    public static int level = 1;
    public static int curLoc = 1;
    public bool isrefresh=false;


    private void OnEnable()
    {
         StateInit();
        isrefresh = false;
    }


    private void StateInit()
    {   
        state = load.PlayerStateList[level];
        maxValues.Add(state.Health);
        maxValues.Add(state.Time);
        maxValues.Add(state.PurposeMoney);
        orderManager.RefreshBase();
        isrefresh=true;
        TextUpdate();
        BarUpdate();
    }

    public void NextLevel()
    {
        state = load.PlayerStateList[level];
        Log.Debug(level);
        maxValues.Clear();
        maxValues.Add(state.Health);
        maxValues.Add(state.Time);
        maxValues.Add(state.PurposeMoney);
        TextUpdate();
        BarUpdate();
    }

    public void StateChange()
    {
        TextUpdate();
        BarUpdate();
        if(state.Profit >= maxValues[2])
        {
            level += 1;
            recordPanelLogic.Win();
            return;
            //成功，推进
        }
        if (OrderManager.isEnd && RefreshButtomLogic.chanceOfRefresh == 0)
        {
            recordPanelLogic.Lose();
        }
    }
    private void TextUpdate()
    {
        texts[0].text = state.Health + " / " + maxValues[0];
        texts[1].text = state.Time + " / " + maxValues[1];
        texts[2].text = state.Profit + " / " + maxValues[2];

    }

    private void BarUpdate()
    {
        stateBars[0].fillAmount = 1f * state.Health / maxValues[0];
        stateBars[1].fillAmount = 1f * state.Time / maxValues[1];
        stateBars[2].fillAmount = Math.Min(1,1f * state.Profit / maxValues[2]);
    }

    public void Restart()
    {
        state.Health = maxValues[0];
        state.Time = maxValues[1];
        state.Profit = 0;
        TextUpdate();
        BarUpdate();
    }
}
