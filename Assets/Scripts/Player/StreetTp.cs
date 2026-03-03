using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StreetTp : MonoBehaviour
{
    public FakeLoadManager fakeLoadManager;
    public GameObject FakeLoad;
    public GameObject Street;
    public GameObject Character;
    public VideoPlayerLogic videoPlayer;
    public void OnEnable()
    {
        videoPlayer.PlayDaily();
    }
    public void ToWork()
    {   
        FakeLoad.SetActive(true);
        Character.SetActive(false);
        fakeLoadManager.WorkLoadBeginner();
        Street.SetActive(false);
    }
}
