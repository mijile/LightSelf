using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class FakeLoadManager : MonoBehaviour
{
    public Image progressBar;
    public TextMeshProUGUI n_text;
    public GameObject roomBackground;
    public GameObject character;
    public GameObject workPanel;
    public GameObject street;
    public GameObject stair;
    public GameObject endPanel;
    public Transform characterLoc;
    public VideoPlayerLogic videoPlayer;
    public CameraController cameraController;
    public float totalTime = 3f; // 总加载时间，单位为秒
    public float incrementRate = 1f; // 每秒增加的进度
    public static bool isLoad = false;

    public void Start()
    {
        StartCoroutine(FakeLoadPass());
    }
    public void TextPassBeginner()
    {   
        StartCoroutine(FakeLoadPass());
    }
    public void OrderDealLoadBeginner()
    {
        StartCoroutine(FakeLoadToWorkSelf());
    }
    public void GameLoadBeginner()
    {
        StartCoroutine(FakeLoadToGame());
    }
    public void WorkLoadBeginner()
    {
        StartCoroutine(FakeLoadToWork());
    }

    public void StreetLoadBeginner()
    {
        StartCoroutine(FakeLoadToStreet());
    }

    public void StairLoadBeginner()
    {
        StartCoroutine(FakeLoadToStair());
    }

    public void EndPanelLoadBeginner()
    {
        videoPlayer.PlayStart();
        StartCoroutine(FakeLoadToEnd());
    }
    
       
    private IEnumerator FakeLoadToEnd()
    {
        isLoad = true;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }
        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        endPanel.SetActive(true);
        roomBackground.SetActive(false);
        isLoad = false;
        gameObject.SetActive(false);
    }
    private IEnumerator FakeLoadToStair()
    {
        isLoad = true;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f; stair.SetActive(true);
        character.SetActive(true);
        characterLoc.localScale = new Vector3(2.5f, 2.5f, 1);
        characterLoc.position = new Vector3(3f, 0.5f, 0);
        CameraController.isMoveAtnow = true;
        cameraController.MoveNow();
        
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }
        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        CameraController.isMoveAtnow = false;
        isLoad = false;
        gameObject.SetActive(false);
    }
    private IEnumerator FakeLoadPass()
    {
        isLoad = true;
        totalTime = 1.5f;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }

        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        isLoad= false;
        gameObject.SetActive(false);
        totalTime = 3f;
    }
    private IEnumerator FakeLoadToWorkSelf()
    {
        isLoad = true;
        totalTime = 1.5f;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }

        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        isLoad = false;
        workPanel.SetActive(true);
        gameObject.SetActive(false);
        totalTime = 3f;
    }
    private IEnumerator FakeLoadToStreet()
    {
        isLoad = true;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        character.SetActive(true);
        characterLoc.position = new Vector3(7.5f, 1.3f, 0);
        characterLoc.localScale = new Vector3(3f, 3f, 1);
        CameraController.isMoveAtnow = true;
        cameraController.MoveNow();
        
        street.SetActive(true);
       
        
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }
        CameraController.isMoveAtnow = false;
        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        
        isLoad = false;
        gameObject.SetActive(false);
    }

    private IEnumerator FakeLoadToWork()
    {
        isLoad = true;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f * progress / totalTime) + "/100";
            yield return null;//结束这一帧的运行
        }

        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        isLoad = false;
        workPanel.SetActive(true);
        gameObject.SetActive(false);
    }

    private IEnumerator FakeLoadToGame()
    {
        isLoad = true;
        float timer = 0f;
        float progress = 0f;
        progressBar.fillAmount = 0f;
        roomBackground.SetActive(true);
        character.SetActive(true);
        characterLoc.localScale = new Vector3(3f, 3f, 1);
        CameraController.isMoveAtnow = true;
        cameraController.MoveNow();
        
        while (timer < totalTime)
        {
            timer += Time.deltaTime;
            progress += incrementRate * Time.deltaTime;

            // 更新进度条和文本
            progressBar.fillAmount = progress / totalTime;
            n_text.text = (int)(100f* progress / totalTime)+ "/100";
            yield return null;//结束这一帧的运行
        }

        // 加载完成后，确保进度条显示完整
        progressBar.fillAmount = 1f;
        isLoad = false;
        CameraController.isMoveAtnow = false;
        gameObject.SetActive(false);
    }
}
