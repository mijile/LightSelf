using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityGameFramework.Runtime;

public class OutDoorLogic : MonoBehaviour
{
    public FakeLoadManager fakeLoadManager;
    public GameObject fakeLoad;
    public GameObject character;
    public GameObject Background;
    public GameObject Panel;

    public void ChangeToWork()
    {   
        fakeLoad.SetActive(true);
        fakeLoadManager.WorkLoadBeginner();
        character.SetActive(false);
        Background.SetActive(false);
    }
}
