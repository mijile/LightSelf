using GameFramework.DataTable;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class RecordPanelLogic : MonoBehaviour
{
    
    //hp,Time,Profit ->
    private List<int> OrderTotalNum = new List<int>();
    [SerializeField]
    private TextMeshProUGUI[] texts;
    public Load load;
    public List<int> SpecialOrder = new List<int>();
    private List<TakeOutOrder>TooList = new List<TakeOutOrder>();
    public Button ClearButton;
    public GameObject reminder;
    public Button reminderButton;
    public GameObject WorkPanel;
    public WorkPanelLogic workPanelLogic;
    public GameObject FakeLoad;
    public TextMeshProUGUI reminderText;
    public FakeLoadManager fakeLoadManager;
    public OrderManager orderManager;
    public MapLogic mapLogic;
    private int StreetNum = 141;
    public static int finalLoc = 0;
    public static int numOfOrder = 0;
    private bool isfirst = true;

    private void OnEnable()
    {
        TooList.Clear();
        SpecialOrder.Clear();
        numOfOrder = 0;
        if (OrderTotalNum.Count == 0)
        {
            OrderTotalNum.Add(0);
            OrderTotalNum.Add(0);
            OrderTotalNum.Add(0);
        }
        TextUpdate();
        
    }

    private void Start()
    {
       
    }
    public void Init()
    {
        
    }
    public void AddOrder(TakeOutOrder tOO)
    {
        numOfOrder++;
        OrderTotalNum[0] += tOO.HealthConsume;
        OrderTotalNum[1] += tOO.TimeConsume;
        OrderTotalNum[2] += tOO.Profit;
        if (tOO.IsSpecialEvent != 0)
        {
            SpecialOrder.Add(tOO.IsSpecialEvent);
        }
        TooList.Add(tOO);
        finalLoc = Math.Max(finalLoc, tOO.PurPosition);
        TextUpdate();
    }

    public void DeleteOrder(TakeOutOrder tOO)
    {
        numOfOrder--;
        OrderTotalNum[0] -= tOO.HealthConsume;
        OrderTotalNum[1] -= tOO.TimeConsume;
        OrderTotalNum[2] -= tOO.Profit;
        if (tOO.IsSpecialEvent != 0)
        {
            SpecialOrder.Remove(tOO.IsSpecialEvent);
        }
        TooList.Remove(tOO);
        finalLoc = 0;
        for (int i=0;i<TooList.Count; i++)
        {
            finalLoc = Math.Max(finalLoc, TooList[i].PurPosition);
        }
        TextUpdate();
    }

    private void EventLoadToStreet()
    {
        FakeLoad.SetActive(true);
        fakeLoadManager.StreetLoadBeginner();
        WorkPanel.SetActive(false);
    }


    public bool RefreshCheck()
    {
        if(StateBarsManager.state.Health < OrderTotalNum[0] || StateBarsManager.state.Time < OrderTotalNum[1])
        {
            reminder.SetActive(true);
            reminderText.text = "目前的体力或时间不足完成这些订单！！！";
            //弹窗提醒
            return false;
        }
        RefreshButtomLogic.chanceOfRefresh -= 1;
        return true;
    }
    public void NormalLoad()
    {
        FakeLoad.SetActive(true);
        fakeLoadManager.OrderDealLoadBeginner();
        WorkPanel.SetActive(false);
    }
    public void ClearOrder()
    {   
        ClearButton.interactable = false;
        if (OrderTotalNum[0] == 0)
        {
            reminder.SetActive(true);
            reminderText.text = "还未未选择任何委托";
            Invoke("EnableButton", 1.5f);
            return;
        }
        if (StateBarsManager.state.Health >= OrderTotalNum[0] && StateBarsManager.state.Time >= OrderTotalNum[1])
        {
            int eventnumber = 0;
            StateBarsManager.state.Health -= OrderTotalNum[0];
            StateBarsManager.state.Time -= OrderTotalNum[1];
            StateBarsManager.state.Profit += OrderTotalNum[2];
            orderManager.RefreshAfterClear();
            if (SpecialOrder.Count <= 0)
            {   
            }
            else
            {  
                int extraHp = 0;
                int extraTime = 0;
                int extraProfit = 0;
                
                for(int i =0;i< SpecialOrder.Count; i++)
                {   
                    if (SpecialOrder[i] > 0 && SpecialOrder[i]<100)
                    {
                        extraHp += SpecialOrder[i];
                    }
                    else if (SpecialOrder[i] < 0)
                    {
                        extraTime -= SpecialOrder[i];
                    }
                    else if (SpecialOrder[i] > 100 && SpecialOrder[i]< 140)
                    {
                        extraProfit += SpecialOrder[i] - 100;
                    }
                    if (SpecialOrder[i] >= 141)
                    {
                        eventnumber = SpecialOrder[i];
                    }
                }
                StateBarsManager.state.Health += extraHp;
                StateBarsManager.state.Time += extraTime;
                StateBarsManager.state.Profit += extraProfit;
                if (extraProfit != 0 && extraHp==0 && extraTime ==0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "收到了客人的小费！额外赚得￥"+extraProfit;
                }
                else if (extraProfit != 0 && extraHp == 0 && extraTime != 0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "不仅收到了客人的小费！额外赚得￥" + extraProfit + "而且路上顺利畅通节省了"+extraTime+"时间！";
                }
                else if(extraProfit != 0 && extraHp != 0 && extraTime == 0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "不仅收到了客人的小费！额外赚得￥" + extraProfit + "而且客人给了点多的菜品,体力值回复了" + extraHp ;
                }
                else if(extraTime !=0 && extraHp == 0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "商家做的飞快！节省了" + extraTime + "分钟！";
                }
                else if (extraTime == 0 && extraHp != 0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "客人给了点多的菜品,体力值回复了" + extraHp;
                }
                else if (extraTime != 0 && extraHp != 0)
                {
                    reminder.SetActive(true);
                    reminderText.text = "不仅商家做的飞快！节省了" + extraTime + "分钟！" +"而且客人给了点多的菜品,体力值回复了" + extraHp;
                }
            }
            //清理数据
            OrderTotalNum[0] = 0;
            OrderTotalNum[1] = 0;
            OrderTotalNum[2] = 0;
            finalLoc = StateBarsManager.curLoc;
            if (StateBarsManager.curLoc ==4 && StateBarsManager.curLoc == 2)
            {
                
                for(int i = 0;i<TooList.Count;i++)
                {
                    finalLoc = Math.Max(finalLoc, TooList[i].PurPosition);
                }
            }
            else if(StateBarsManager.curLoc ==1)
            {
                for (int i = 0; i < TooList.Count; i++)
                {
                    if (TooList[i].PurPosition == 4)
                    {
                        finalLoc = 4;
                        break;
                    }
                    if (TooList[i].PurPosition == 5)
                    {
                        finalLoc = 5;
                    }
                    if (finalLoc != 5 && (TooList[i].PurPosition==2 || TooList[i].PurPosition==3))
                    {
                        finalLoc = TooList[i].PurPosition;
                    }
                }
            }
            else if(StateBarsManager.curLoc == 3)
            {
                for (int i = 0; i < TooList.Count; i++)
                {
                    if (TooList[i].PurPosition == 4)
                    {
                        finalLoc = 4;
                        break;
                    }
                    if (finalLoc == 3 &&TooList[i].PurPosition == 5)
                    {
                        finalLoc = 5;
                    }
                    if ((TooList[i].PurPosition == 2 || TooList[i].PurPosition == 1))
                    {
                        finalLoc = TooList[i].PurPosition;
                    }
                }
            }
            else
            {
                for (int i = 0; i < TooList.Count; i++)
                {
                    if (TooList[i].PurPosition == 4)
                    {
                        finalLoc = 4;
                        break;
                    }
                    if (TooList[i].PurPosition == 1)
                    {
                        finalLoc = 1;
                    }
                    if (finalLoc != 1 && (TooList[i].PurPosition == 2 || TooList[i].PurPosition == 3))
                    {
                        finalLoc = TooList[i].PurPosition;
                    }
                }
            }
            StateBarsManager.curLoc = finalLoc;
            
            mapLogic.ChangeLoc();
            //清理数据
            TooList.Clear();
            SpecialOrder.Clear();
            numOfOrder = 0;
            TextUpdate();
            Invoke("EnableButton", 1.5f);
            if (eventnumber == StreetNum && !OrderManager.isPassEvent)
            {
                OrderManager.isPassEvent = true;
                EventLoadToStreet();
            }
            else
            {
                NormalLoad();
            }
        }
        else
        {
            Log.Debug("结算失败");
            reminder.SetActive(true);
            TextUpdate();
            if (StateBarsManager.state.Health < OrderTotalNum[0] && StateBarsManager.state.Time < OrderTotalNum[1])
            {
                reminderText.text = "目前的体力和时间不足";
                //弹窗提醒
            }
            else if (StateBarsManager.state.Health < OrderTotalNum[0])
            {
                reminderText.text = "目前的体力不足";
                //提醒体力不足
            }
            else
            {
                reminderText.text = "目前的时间不足";
                //提醒时间不足
            }
            Invoke("EnableButton", 1.5f);
        }
    }

    private void TextUpdate()
    {
        texts[0].text = "total hp : " + OrderTotalNum[0];
        texts[1].text = "total time : " + OrderTotalNum[1];
        texts[2].text = "total profit : " + OrderTotalNum[2];

    }

    public void Restart()
    {
        OrderTotalNum[0] = 0;
        OrderTotalNum[1]=0;
        OrderTotalNum[2]=0;
        TooList.Clear();
        SpecialOrder.Clear();
    }

    public void Win()
    {   
        reminder.SetActive(true);
        reminderText.text = "恭喜你成功赚够目标金额！！！";
        reminderButton.onClick.AddListener(workPanelLogic.Next);
    }

    public void Lose()
    {
        reminder.SetActive(true);
        reminderText.text = "很遗憾,你没有成功赚够目标金额";
        reminderButton.onClick.AddListener(workPanelLogic.Restart);
    }
    void EnableButton()
    {
        ClearButton.interactable = true;
    }
}
