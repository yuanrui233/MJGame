using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class keep : MonoBehaviour
{
    private void Start()
    {
        DontDestroyOnLoad(gameObject);//在加载新场景时不销毁脚本挂载的对象
        
    }
}
