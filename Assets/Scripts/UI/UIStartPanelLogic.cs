using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public class UIStartPanelLogic : MonoBehaviour
{
    public VideoPlayerLogic videoPlayer;

    private void OnEnable()
    {
        videoPlayer.PlayStart();
    }


}
