using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class VolumeSetting : MonoBehaviour
{
    public Image stateBar;
    public GameObject StartPanel;
    public TextMeshProUGUI volumeText;
    public VideoPlayerLogic videoPlayerLogic;

    private void Update()
    {
        if (Input.GetKey(KeyCode.D))
        {
            volumeNumUp();
        }
        else if (Input.GetKey(KeyCode.A))
        {
            volumeNumDown();
        }
    }
    public void volumeNumUp()
    {
        if (VideoPlayerLogic.volumeNum <= 99)
        {
            VideoPlayerLogic.volumeNum += 1;
            videoPlayerLogic.SetVolume();
        }

        stateBar.fillAmount= (VideoPlayerLogic.volumeNum/100f);
        volumeText.text = "“Ù¡ø:" + VideoPlayerLogic.volumeNum + "/100";
    }

    public void volumeNumDown()
    {
        if (VideoPlayerLogic.volumeNum >= 1)
        {
            VideoPlayerLogic.volumeNum -= 1;
            videoPlayerLogic.SetVolume();
        }
        stateBar.fillAmount = (VideoPlayerLogic.volumeNum / 100f);
        volumeText.text = "“Ù¡ø:" + VideoPlayerLogic.volumeNum + "/100";
    }

    public void ReturnToMenu()
    {
        StartPanel.SetActive(true);
        gameObject.SetActive(false);
    }
}
