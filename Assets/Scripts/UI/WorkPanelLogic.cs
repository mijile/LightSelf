using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class WorkPanelLogic : MonoBehaviour
{   

    public StateBarsManager StateBarsManager;
    public OrderManager OrderManager;
    public RecordPanelLogic RecordPanelLogic;
    public Button reminderButton;
    public VideoPlayerLogic videoPlayerLogic;
    public MapLogic mapLogic;
    public FakeLoadManager fakeLoadManager;
    public GameObject fakeLoadPanel;
    public GameObject Reminder;
    public List<int> chanceGroup = new List<int>();
    private bool isinit = true;
    private bool isRemind = true;
    private bool frontRemind = true;

    private void Start()
    {                       //level
        chanceGroup.Add(0);//1 初始 第一天上午上班
        chanceGroup.Add(1);//2 第一天下午上班
        chanceGroup.Add(3);//3第二天上午上班
        chanceGroup.Add(1);//4第二天下午上班
        chanceGroup.Add(1);//5第三天上午上班
        chanceGroup.Add(1);//6第三天下午上班
        chanceGroup.Add(3);//over
    }

    private void OnEnable()
    {
        if (isinit)
        {
            isinit= false;
            return;
        }
        
        if (StateBarsManager.level == 3 && !frontRemind && !isRemind)
        {
            Reminder.SetActive(true);
            isRemind = true;
        }
        if (StateBarsManager.level == 3 && frontRemind)
        {
            frontRemind = false;
            isRemind = false;
        }
        videoPlayerLogic.PlayAtWork();
    }
    public void Restart() {
        if (StateBarsManager.level == 3)
        {
            OrderManager.isPassEvent = false;
            Reminder.SetActive(true);
            TextManager.novelIndex = 47;
            StreetTalk.chanceOfInteract = 1;
        }
        reminderButton.onClick.RemoveListener(Restart);
        StateBarsManager.Restart();
        OrderManager.RefreshOrder();
        RecordPanelLogic.Restart();
        RefreshButtomLogic.chanceOfRefresh = 3;
        OrderManager.isfirst=true;
        StateBarsManager.curLoc = 1;
        mapLogic.ChangeLoc();
        fakeLoadPanel.SetActive(true);
        fakeLoadManager.OrderDealLoadBeginner();
    }

    public void Next()
    {
        BedTriggerLogic.chanceOfInteract += chanceGroup[StateBarsManager.level - 1];
        Log.Debug("剩下次数"+BedTriggerLogic.chanceOfInteract);
        reminderButton.onClick.RemoveListener(Next);
        StateBarsManager.NextLevel();
        OrderManager.RefreshOrder();
        RecordPanelLogic.Restart();
        RefreshButtomLogic.chanceOfRefresh = 3;
        StateBarsManager.curLoc = 1;
        mapLogic.ChangeLoc();
        fakeLoadPanel.SetActive(true);
        if (StateBarsManager.level != 5)
        {
            fakeLoadManager.GameLoadBeginner();
            
        }
        else
        {
            fakeLoadManager.StairLoadBeginner();
        }
        gameObject.SetActive(false);
    }

}
