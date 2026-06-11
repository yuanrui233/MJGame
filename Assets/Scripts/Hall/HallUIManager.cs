using System.Collections;
using System.Collections.Generic;
using UnityEditor.Search;
using UnityEngine;

public class HallUIManager : MonoBehaviour
{
    [Header("弹窗关联")] 
    public GameObject crateRoomPanle;

    public GameObject joinRoomPanle;

    [Header("动画组件")]
    public UIAnimationHelper animationHelper;
    
    public void ShowCreateRoomUI()
    {
        animationHelper.ShowUI(crateRoomPanle);
    }

    public void HideRoomUI()
    {
        animationHelper.HideUI(crateRoomPanle);
    }

    public void ShowJoinRoomUI()
    {
        animationHelper.ShowUI(joinRoomPanle);
    }

    public void HideJoinRoomUI()
    {
        animationHelper.HideUI(joinRoomPanle);
    }
    
}
