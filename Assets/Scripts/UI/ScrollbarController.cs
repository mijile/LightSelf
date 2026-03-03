using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityGameFramework.Runtime;

public class ScrollbarController : MonoBehaviour
{
    public Scrollbar scrollbar;
    public RectTransform scrollbarRect;
    public float scrollSpeed = 0.1f;

    void Update()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        scrollbar.value += scroll * scrollSpeed;
        /*if (scrollbarRect.rect.Contains(Input.mousePosition))
        {    
            float scroll = Input.GetAxis("Mouse ScrollWheel");
            scrollbar.value += scroll * scrollSpeed;
        }*/
    }
}
