using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class BedTriggerLogic : MonoBehaviour
{
    public static int nowToText = 1;
    public static int chanceOfInteract = 3;
    public TextManager textManager;
    public GameObject TextPanel;
    public GameObject door;
    public SpriteRenderer bedSprite;

    public void Update()
    {
        if(chanceOfInteract >= 1)
        {
            bedSprite.color = Color.red;
            door.SetActive(false);
        }
        else
        {
            bedSprite.color = Color.white;
            door.SetActive(true);
        }
    }
    public void LoadText()
    {   
        if(chanceOfInteract<=0)
        {
            return;
        }
        chanceOfInteract--;
        TextPanel.SetActive(true);
        Log.Debug("text成功打开");
        textManager.ChangeNextRoom();
    }
}
