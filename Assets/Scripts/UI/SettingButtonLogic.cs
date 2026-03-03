using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SettingButtonLogic : MonoBehaviour
{
    public GameObject VolumeSettingPanel;
    public GameObject StartPanel;

    public void ChangToSetting()
    {
        VolumeSettingPanel.SetActive(true);
        StartPanel.SetActive(false);
    }
}
