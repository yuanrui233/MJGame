// MainPageButtons.cs（挂在主界面按钮上）
using UnityEngine;
using UnityEngine.UI;

public class MainPageButtons : MonoBehaviour
{
    [SerializeField] private UIManager uiManager;

    public void OnLoginButtonClick()
    {
        Debug.Log("1111");
        uiManager.ShowLoginPopup();
    }

    public void OnRegisterButtonClick()
    {
        uiManager.ShowRegisterPopup();
    }
    
    public void loadMainScence()
    {
        SceneLoader.Instance.LoadMainScene();
    }

    public void escPopup_Login()
    {
        uiManager.escPopup_Login();
    }
    
    public void escPopup_Register()
    {
        uiManager.escPopup_Register();
    }
    
}
