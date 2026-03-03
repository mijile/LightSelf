using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class QuitLogic : MonoBehaviour
{
    public void Quit()
    {
        #if UNITY_EDITOR
        // 在编辑器中运行时停止播放
        EditorApplication.isPlaying = false;
        #else
        // 在构建后的应用程序中退出游戏
        Application.Quit();
        #endif
    }
}
