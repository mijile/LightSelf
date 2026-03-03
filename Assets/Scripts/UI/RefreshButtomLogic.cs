using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RefreshButtomLogic : MonoBehaviour
{
    public static int chanceOfRefresh=3;
    public Button RefreshButton;
    public RecordPanelLogic recordPanelLogic;
    [SerializeField]
    private OrderManager orderManager;
    [SerializeField]
    private TextMeshProUGUI n_text;
    public Scrollbar scrollbar;
    void Update()
    {
        if(chanceOfRefresh <= 0)
        {
            RefreshButton.interactable = false;
        }
        else
        {
            RefreshButton.interactable = true;
        }
        n_text.text = "refresh:\n" + chanceOfRefresh;
    }

    public void ButtonOnClick()
    {
        if (chanceOfRefresh>=1)
        {
            orderManager.RefreshOrder();
        }
        scrollbar.value = 0;
        if (OrderManager.isEnd && RefreshButtomLogic.chanceOfRefresh == 0)
        {
            recordPanelLogic.Lose();
        }
    }
}
