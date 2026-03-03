using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class RoomPlayer : MonoBehaviour
{
    public VideoPlayerLogic videoPlayer;
    public Transform characterLoc;
    public static int WakeOrBack = 0;
    //0Wake£¬1Back
    private void OnEnable()
    {
        videoPlayer.PlayDaily();
        if (WakeOrBack==0)
        {
            characterLoc.position = new Vector3(-4f, -2f, 0);
            WakeOrBack=1;
        }
        else
        {
            characterLoc.position = new Vector3(12.8f, -6.5f, 0);
        }
    }
}
