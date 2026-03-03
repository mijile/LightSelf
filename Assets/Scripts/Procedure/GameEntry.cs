using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityGameFramework.Runtime;

public partial class GameEntry : MonoBehaviour
{   

    // Start is called before the first frame update
    private void Start()
    {
        InitBuiltinComponents();
        Log.Debug("初始化成功");
        //初始化组件,可以用GameEntry.调用组件
    }

}
