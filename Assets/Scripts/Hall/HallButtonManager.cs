using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HallButtonManager : MonoBehaviour
{
    [SerializeField] private HallUIManager uihallManager;
    // 存储所有Toggle的引用（自动收集）
    private List<Toggle> allToggles = new List<Toggle>();

    void Start()
    {
        // 自动收集当前物体下的所有Toggle（包括子物体）
        Toggle[] toggles = GetComponentsInChildren<Toggle>(true);
        allToggles.AddRange(toggles);
    }

    public void showCreatRoom()
    {
        uihallManager.ShowCreateRoomUI();
    }

    public void hideRoom()
    {
        uihallManager.HideRoomUI();
    }
    
    //提交所有信息
    public void OnSubmitClick()
    {
        // 存储所有勾选的Label文本
        List<string> checkedLabels = new List<string>();

        // 遍历所有Toggle，筛选已勾选的
        foreach (var toggle in allToggles)
        {
            if (toggle.isOn) // 判断是否勾选
            {
                // 获取关联的Label文本
                Text label = toggle.GetComponentInChildren<Text>();
                if (label != null)
                {
                    checkedLabels.Add(label.text);
                }
            }
        }

        // 处理结果（示例：打印所有勾选的文本）
        if (checkedLabels.Count > 0)
        {
            Debug.Log("已勾选的选项：");
            foreach (var labelText in checkedLabels)
            {
                Debug.Log($"- {labelText}");
            }
        }
        else
        {
            Debug.Log("未勾选任何选项");
        }
    }
    
}
