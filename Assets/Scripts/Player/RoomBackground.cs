 using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomBackground : MonoBehaviour
{
    public SpriteRenderer sprite;
    public static int NowTime = 0;
    public List<Color> Colors = new List<Color>();
    public VideoPlayerLogic videoPlayer;
    //0 °×Ìì£¬1ÍíÉÏ
    public void ChangeBackground()
    {
        sprite.color = Colors[NowTime];
        if (NowTime == 1)
        {
            videoPlayer.PlayAtLoss();
        }
        else
        {
            videoPlayer.PlayDaily();
        }
    }
}
