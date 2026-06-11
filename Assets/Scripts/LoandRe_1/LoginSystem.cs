using System;
using System.Collections;
using System.Collections.Generic;
using DataUnit;
using dataUnit.SimpleUDP;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.SceneManagement;

// LoginSystem.cs（拆分后，仅处理登录逻辑）
using UnityEngine.UI;


public class LoginSystem : MonoBehaviour
{
    [Header("登录弹窗元素")]
    [SerializeField] private InputField usernameInput;
    [SerializeField] private InputField passwordInput;
    [SerializeField] private Text errorText;
    private MyUdpClient udpClient;
    
    
    private void Start()
    {
        // 初始化 UDP 客户端并订阅事件
        udpClient = MyUdpClient.Instance;
         // 监听服务器响应
        udpClient.OnDisconnectServer += OnServerDisconnect; // 监听断开连接
    }
    
    private void OnDestroy()
    {
        // 取消订阅，避免内存泄漏
        if (udpClient != null)
        {
            udpClient.OnReceiveData -= OnReceiveServerData;
            udpClient.OnDisconnectServer -= OnServerDisconnect;
        }
    }
    

    public void ProcessLogin()
    {
        string username = usernameInput.text.Trim();
        string password1 = passwordInput.text.Trim();

        if (string.IsNullOrEmpty(username))
        {
            ShowError("请输入用户名");
            return;
        }
        if (string.IsNullOrEmpty(password1))
        {
            ShowError("请输入密码");
            return;
        }
        
        // 1. 封装登录数据到 LoginActive
        PB.userInfo = new UserInfoDataEntity();
        PB.userInfo.userDataEntity.account = username;
        PB.userInfo.userDataEntity.password = password1;
        PB.userInfo.userAction = 2;
 
        try
        {
            // 2. 使用 Protobuf 序列化数据（适配你的 ProtobufHelper）
            byte[] loginBytes = PB.userInfo.toByte(); // 调用你定义的序列化方法
            
            // 3. 通过 UDP 发送数据（指定 opcode，需与服务器约定登录指令的 opcode）
            bool sendSuccess = udpClient.SendData(loginBytes, 10);

            if (!sendSuccess)
            {
                ShowError("发送失败，请检查网络状态");
            }
            else
            {
                ShowError("登录请求已发送，正在验证...");
                errorText.color = Color.yellow; // 提示颜色区分
            }
        }
        catch (Exception ex)
        {
            ShowError($"数据处理失败：{ex.Message}");
            Debug.LogError($"登录数据序列化/发送失败：{ex}");
        }
        
        
    }

    // 处理服务器返回的响应数据

    public void OnReceiveServerData(ClinetReceivePacket packet)
    {
        
        // 根据服务器返回的 opcode 判断是否是登录响应
        // 假设登录响应的 opcode 为 0x12（与服务器约定）
        Byte[] by = packet.payload.ToArray();
        //Debug.Log(by[0]);
        if (by[0]==1)
        {
            try
            {
                // 反序列化服务器返回的数据（假设服务器返回 LoginActive 结构，包含错误信息）
                UserInfoDataEntity response = ProtobufHelper.DederializerFromByte<UserInfoDataEntity>(by);
                Debug.Log(response.systemError.result==1);
                
                // 检查服务器返回的错误信息
                if (response!=null&&response.systemError.result==0)
                {
                    Debug.Log("3");
                    // 登录成功，跳转到主场景
                    //ShowError("登录成功，正在进入游戏...");
                    // errorText.color = Color.green;
                    //SceneLoader.Instance.LoadMainScene(); // 延迟跳转，给玩家提示时间
                    SceneManager.LoadScene("MainScence");
                }
                else
                {
                    Debug.Log("2");
                }
            }
            catch (Exception ex)
            {
                Debug.LogError($"登录响应解析失败：{ex}");
            }
        }
    }
    
    private void Update()
    {

        ClinetReceivePacket cl = null;
        cl = udpClient.GetData();
        if (cl != null)
        {
            OnReceiveServerData(cl);
        }
        
    }

    // 服务器断开连接时处理
    private void OnServerDisconnect()
    {
        ShowError("与服务器断开连接，请重试");
    }

    private void ShowError(string message)
    {
        errorText.text = message;
        errorText.color = Color.red;
    }

    public void hideError_Login()
    {
        errorText.text = null;
        errorText.color = Color.white;
    }
    
}
