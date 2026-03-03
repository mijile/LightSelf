using GameFramework.DataTable;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;
using UnityEngine.UI;
using TMPro;
using Random = UnityEngine.Random;

public class OrderManager : MonoBehaviour
{
    [SerializeField]
    public Load load;
    public TextMeshProUGUI[] texts;
    public List<Image> ordersImages = new List<Image>();
    public List<Sprite> sprites = new List<Sprite>();
    public List<OrderLogic> orderLogics = new List<OrderLogic>();
    public GameObject Street;
    public GameObject WorkPanel;
    public WorkPanelLogic workPanelLogic;
    public RecordPanelLogic recordPanel;
    public static bool isfirst = true;
    public static bool isInit = false;
    public static bool isEnd = true;
    public static bool isPassEvent=false;

    private void OnEnable()
    {

    }

    private void LoadWork()
    {
        RefreshBase();
        isInit = true;
    }
    public void RefreshAfterClear()
    {
        RefreshBase();
    }
    public void RefreshOrder()
    {
        isEnd= true;
        if (recordPanel.RefreshCheck())
        {   
            RefreshBase();
        }
    }

    public void RefreshBase()
    {   

        int index = 1;
        int ranNum = 0;
        if (StateBarsManager.curLoc <= 3)
        {
            index += 40 * StateBarsManager.curLoc - 40;
            ranNum = 39;
        }
        else
        {
            index = 121 + (10) * (StateBarsManager.curLoc - 4);
            ranNum = 9;
        }
        for (int i = 0; i < 6; ++i)
        {
            
            int random = Random.Range(index, index + ranNum);
            TakeOutOrder t = load.TakeOutOrderList[random-1];
            if (StateBarsManager.state.Health >= t.HealthConsume && StateBarsManager.state.Time >= t.TimeConsume)
            {
                isEnd = false;
            }
            orderLogics[i].tOO = t;
            texts[i].text = "To: " + t.PurPosition + " ￥: " + t.Profit + "\n" + "Hp: " + t.HealthConsume + " Time: " + t.TimeConsume;
            orderLogics[i].RefreshMessenge();
            if (t.Kind <= 2)
            {
                ordersImages[i].sprite = sprites[0];
            }
            else if (t.Kind == 3)
            {
                ordersImages[i].sprite = sprites[1];
            }
            else
            {
                ordersImages[i].sprite = sprites[2];
            }
            //根据订单类型调整外框
        }
        if (StateBarsManager.level == 3 && !isPassEvent)
        {
            orderLogics[0].tOO = load.TakeOutOrderList[140];
            texts[0].text = "To: " + orderLogics[0].tOO.PurPosition + " ￥: " + orderLogics[0].tOO.Profit + "\n" + "Hp: " + orderLogics[0].tOO.HealthConsume + " Time: " + orderLogics[0].tOO.TimeConsume;
            orderLogics[0].RefreshMessenge();
            if (orderLogics[0].tOO.Kind <= 2)
            {
                ordersImages[0].sprite = sprites[0];
            }
            else if (orderLogics[0].tOO.Kind == 3)
            {
                ordersImages[0].sprite = sprites[1];
            }
            else
            {
                ordersImages[0].sprite = sprites[2];
            }
        }
    }
}
