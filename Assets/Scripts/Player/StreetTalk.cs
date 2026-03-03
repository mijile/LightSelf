using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class StreetTalk : MonoBehaviour
{
    public TextManager textManager;
    public GameObject textPanel;
    public static int chanceOfInteract = 1;

    public void LoadText()
    {
        if (chanceOfInteract <= 0)
        {
            return;
        }
        chanceOfInteract--;
        textPanel.SetActive(true);
        textManager.ChangeNextStreet();
    }
}
