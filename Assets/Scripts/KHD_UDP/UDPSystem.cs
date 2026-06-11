using System;
using System.Collections;
using System.Collections.Generic;
using DataUnit;
using dataUnit.SimpleUDP;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UDPSystem : MonoBehaviour
{
    private MyUdpClient udpClient;
    public static UDPSystem Instance { get; private set; }
    
    private void Awake()
    {
        if (Instance == null)
        {
            Instance = this;
            DontDestroyOnLoad(gameObject); // 跨场景保留
        }
        else
        {
            Destroy(gameObject);
        }
    }
    
}
