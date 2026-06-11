using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

public class SceneLoader : MonoBehaviour
{
    [Header("加载配置")]
    [SerializeField] private string mainSceneName = "MainScence"; // 主场景名称
    [SerializeField] private GameObject loadingScreen; // 加载过渡界面

    // 单例模式，确保场景加载器全局唯一
    public static SceneLoader Instance { get; private set; }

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

    // 加载主场景（公开方法，供其他系统调用）
    public void LoadMainScene()
    {
        // if (loadingScreen != null)
        // {
        //     loadingScreen.SetActive(true); // 显示加载界面
        // }
        // StartCoroutine(LoadSceneAsync(mainSceneName));
        
        SceneManager.LoadScene(mainSceneName);
    }
    
}

