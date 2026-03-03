using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class MapLogic : MonoBehaviour
{
    public List<Image> Images = new List<Image>();
    public List<Color> Colors = new List<Color>();
    public void ChangeLoc()
    {
        for(int i = 0; i < Images.Count; i++)
        {
            Images[i].color = Colors[0];
        }
        Images[StateBarsManager.curLoc - 1].color = Colors[1];
    }
}
