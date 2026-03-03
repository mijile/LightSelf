using System.Collections;
using System.Collections.Generic;
using TMPro;
using Unity.VisualScripting;
using UnityEngine;
using UnityGameFramework.Runtime;

public class CameraController : MonoBehaviour
{
    public Transform target; // 角色对象的 Transform 组件
    public Canvas canvas;
    public Vector3 offset;   // 相机与角色之间的偏移量
    public static bool isMoveAtnow=true;
    private void Start()
    {
        MoveNow();
    }

    void Update()
    {
        if (target != null&& !isMoveAtnow)
        {
           
             // 计算相机的目标位置
             Vector3 targetPosition = target.position + offset;
             // 使用 SmoothDamp 函数实现平滑移动，可以根据需要调整第三个参数来控制平滑度
             transform.position = Vector3.Lerp(transform.position, targetPosition, 0.1f);
             canvas.transform.position = Vector3.Lerp(transform.position, targetPosition, 0.1f);
        }
        else
        {
            MoveNow();
        }
    }
    public void MoveNow()
    {
        transform.position = target.position;
        canvas.transform.position = target.position;
    }
}
