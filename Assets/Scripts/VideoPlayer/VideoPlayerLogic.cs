using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class VideoPlayerLogic : MonoBehaviour
{
    [SerializeField]
    public List<AudioSource> audioSources = new List<AudioSource>();
    public static float volumeNum = 50f;
    public static int nowPlay=0;
    /*
     0.Start
     1.TheNormalDailyLife
     2.AtWork
     3.AtLoss
     4.audioeffect1
     5.audioeffect2
     */

    public void PlayEffect1()
    {
        audioSources[4].Play();
    }
    public void PlayEffect2()
    {
        audioSources[5].Play();
    }
    public void SetVolume()
    {
        for (int i = 0; i < audioSources.Count; i++)
        {
            if (i == 2)
            {
                audioSources[i].volume = (volumeNum / 200f);
            }
            else
            {
                audioSources[i].volume = (volumeNum / 100f);
            }
        }
    }
    public void AllStop()
    {
        for (int i = 0; i < audioSources.Count; i++)
        {
                audioSources[i].Stop();
        }
    }
    public void PlayStart()
    {
        if (nowPlay == 0)
        {
            return;
        }
        AllStop();
        nowPlay = 0;
        audioSources[0].Play();
    }
    public void PlayDaily()
    {
        if (nowPlay == 1)
        {
            return;
        }
        AllStop();
        nowPlay = 1;
        audioSources[1].Play();
    }
    public void PlayAtWork()
    {
        if (nowPlay == 2)
        {
            return;
        }
        AllStop();
        nowPlay = 2;
        audioSources[2].Play();
    }
    public void PlayAtLoss()
    {
        if (nowPlay == 3)
        {
            return;
        }
        AllStop();
        nowPlay = 3;
        audioSources[3].Play();
    }
}
