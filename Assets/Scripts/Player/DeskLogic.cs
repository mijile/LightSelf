using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class DeskLogic : MonoBehaviour
{
    public GameObject diaryPanel;
    public DiaryManager diaryManager;
    public CharacterControllerScript characterControllerScript;
    public VideoPlayerLogic videoPlayer;

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.Escape)) CloseDiary();

    }

    public void OpenDiary()
    {
        diaryManager.nowPage = 1;
        diaryPanel.SetActive(true);
        diaryManager.ShowDiary();
        TextManager.isRead = true;
    }

    public void CloseDiary()
    {
        videoPlayer.PlayDaily();
        DiaryManager.isPlaying = false;
        diaryPanel.SetActive(false);
        TextManager.isRead = false;
    }
}
