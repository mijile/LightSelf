using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class UIStartBottomLogic : MonoBehaviour
{
    [SerializeField]
    private Button m_BtnChange;
    [SerializeField]
    private GameObject m_Panel;
    [SerializeField]
    private GameObject fakeLord;
    public GameObject Reminder;
    public FakeLoadManager fakeLoadManager;

    public void OnChangeClick()
    {       
        Reminder.SetActive(true);
        CameraController.isMoveAtnow = false;
        fakeLord.SetActive(true);
        fakeLoadManager.GameLoadBeginner();
        m_Panel.SetActive(false);
    }
}