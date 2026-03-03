using GameFramework.DataTable;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;
using TMPro;
using System.IO;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;
using UnityEngine.Video;
using System.ComponentModel;

public class DiaryManager : MonoBehaviour
{
    public TextMeshProUGUI n_text;
    public TextMeshProUGUI n_date;
    public Image n_image;
    public DiaryPage nowDiary;
    public Load load;
    public int nowPage = 0;
    public int nowMaxPage=4;
    private List<int> maxNum=new List<int>();
    private bool isinit = true;
    public  static bool isPlaying = false;
    public VideoPlayerLogic videoPlayer;
    private void OnEnable()
    {
        LoadDiary();
    }

    
    private void LoadDiary()
    {
        nowDiary = load.DiaryPageList[nowPage];
        n_text.text = nowDiary.Text;
        n_date.text = "时间:" + nowDiary.Date;
        isinit = true;
    }

    public void PageUp()
    {   
        if(nowPage+1 <= nowMaxPage)
        {
            //播放动画
            nowPage += 1;
            ShowDiary();
        }
        else
        {
            ShowStop();
        }
    }

    private void ShowStop()
    {
        n_text.text = "后面的内容暂未解锁";
        n_date.text = "时间:" + "????";
        //放一个锁的图片
        /*if (nowDiary.PicturePath != "none")
        {
            Texture2D texture = Resources.Load<Texture2D>(nowDiary.PicturePath);
            n_image.sprite = Sprite.Create(texture, new Rect(0, 0, texture.width, texture.height), Vector2.one * 0.5f);
        }*/
    }

    public void PageDown() {
        if (nowPage >= 2)
        {
            //播放动画
            nowPage -= 1; 
            ShowDiary();
        }
    }

    public void ShowDiary()
    {

        /*Encoding encoding = Encoding.GetEncoding("utf-8");
        byte[] fileBytes = File.ReadAllBytes("Assets/PlotText/Diary/OldDiary.txt");
        Log.Debug(encoding.GetString(fileBytes));*/
        //Log.Debug(nowDiary.Text);
        //Log.Debug(nowDiary.Number);
        //nowMaxPage = maxNum[StateBarsManager.level];
        if (!isPlaying)
        {
            videoPlayer.PlayAtLoss();
            isPlaying = true;
        }
        nowMaxPage = Math.Min(StateBarsManager.level * 5,19);
        nowDiary = load.DiaryPageList[nowPage];
        n_text.text = nowDiary.Text;
        n_date.text = "时间:"+nowDiary.Date;
    }
}
