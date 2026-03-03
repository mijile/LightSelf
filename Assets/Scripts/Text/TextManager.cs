using GameFramework.DataTable;
using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class TextManager : MonoBehaviour
{
    public static int novelIndex=1;
    public TextMeshProUGUI n_text;
    public Image n_image;
    public Sprite[] textures;
    public TestText1 nowText;
    public Load load;
    private Dictionary<string, Sprite> spriteDictionary = new Dictionary<string, Sprite>();
    public bool isinit=false;
    public bool isfirst=true;
    public RoomBackground roomback;
    public FakeLoadManager fakeLoadManager;
    public GameObject fakeLoadPanel;
    public GameObject stair;
    public VideoPlayerLogic videoPlayer;
    public static bool isRead=false;


    private void OnEnable()
    {   
        LoadText();
        //ProcedureScene.FinishTextInit += LoadText;
    }
    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space)) Change();
    }

    public void LoadText()
    {   if(!isinit)
        {
            novelIndex = 1;
            spriteDictionary.Add("xiaomu", textures[0]);
            spriteDictionary.Add("xiaojiang", textures[1]);
            nowText = load.textDataList[novelIndex];
            n_image.sprite = spriteDictionary[nowText.LeftPerson];
            n_text.text = nowText.Text;
            isinit=true;
        }
    }
    public void ChangeNextStair()
    {
        Change();
    }

    public void ChangeNextStreet()
    {
        Change();
    }
    public void ChangeNextRoom()
    {
        Change();
    }
    public void Change()
    {
        isRead = true;
        if (!isinit)
        {
            return;
        }
        nowText = load.textDataList[novelIndex];
        if (isfirst)
        {
            RoomBackground.NowTime = nowText.Time;
            roomback.ChangeBackground();
            isfirst = false;
        }
        if (nowText.Symbol == "*")
        {
            novelIndex++;
            isfirst = true;
            if(nowText.Text == "Fake")
            {
                FakeLoadShort();
            }
            else if (nowText.Text == "FakeToRoom")
            {
                fakeLoadPanel.SetActive(true);
                stair.SetActive(false);
                fakeLoadManager.GameLoadBeginner();
            }
            else if (nowText.Text == "FakeToEnd")
            {
                fakeLoadPanel.SetActive(true);
                fakeLoadManager.EndPanelLoadBeginner();
            }
            else if(nowText.Text == "FakeAndMusic")
            {
                videoPlayer.PlayStart();
                FakeLoadShort();
            }
            StopText();
            return;
        }
        n_text.text = nowText.Text;
        n_image.sprite = spriteDictionary[nowText.LeftPerson];
        novelIndex++;
    }
    public void StopText()
    {
        isRead =false;
        gameObject.SetActive (false);
    }

    public void FakeLoadShort()
    {
        fakeLoadPanel.SetActive (true);
        fakeLoadManager.TextPassBeginner();
    }
}
