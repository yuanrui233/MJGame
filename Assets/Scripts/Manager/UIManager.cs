// 作用：登录场景内的弹窗显隐控制（同一场景 UI 管理）

using System;
using UnityEngine;
using UnityEngine.UI;

public class UIManager : MonoBehaviour
{
    [Header("弹窗关联")]
    public GameObject loginPopup;   // 登录弹窗
    public GameObject registerPopup;// 注册弹窗
    public GameObject namePopup;    // 取名弹窗
    public GameObject startB;

    [Header("动画组件")]
    public UIAnimationHelper animationHelper;

    private LoginSystem lo;
    private RegisterSystem re;

    private void Start()
    {

        lo = GetComponent<LoginSystem>();
        re = GetComponent<RegisterSystem>();
    }

    // 显示登录弹窗（主界面按钮调用）
    public void ShowLoginPopup()
    {
        animationHelper.HideUI(startB);
        animationHelper.ShowUI(loginPopup);
    }

    // 显示注册弹窗（主界面按钮调用）
    public void ShowRegisterPopup()
    {
        animationHelper.HideUI(loginPopup);
        animationHelper.ShowUI(registerPopup);
    }

    // 隐藏所有弹窗（为场景跳转做准备）
    public void HideAllPopups()
    {
        animationHelper.HideUI(loginPopup);
        animationHelper.HideUI(registerPopup);
        animationHelper.HideUI(namePopup);
    }

    public void escPopup_Login()
    {
        animationHelper.HideUI(loginPopup);
        animationHelper.ShowUI(startB);
        //lo.hideError_Login();
    }
    
    public void escPopup_Register()
    {
        animationHelper.HideUI(registerPopup);
        animationHelper.ShowUI(startB);
        //re.hideError_Re();
    }
    


}
