// RegisterSystem.cs（新增，处理注册流程）

using System;
using DataUnit;
using dataUnit.SimpleUDP;
using UnityEngine;
using UnityEngine.UI;

public class RegisterSystem : MonoBehaviour
{
    [Header("注册弹窗元素")]
    [SerializeField] private InputField regUsernameInput;
    [SerializeField] private InputField regPasswordInput;
    [SerializeField] private Text regErrorText;

    [Header("取名页面")]
    [SerializeField] private GameObject nameInputPopup; // 取名弹窗
    
    private LoginDataEntity loginDataEntity;
    private MyUdpClient udpClient;
    private void Start()
    {
        // 初始化 UDP 客户端并订阅事件
        udpClient = MyUdpClient.Instance;
        udpClient.OnReceiveData += OnReceiveServerData; // 监听服务器响应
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
    public void ProcessRegister()
    {
        string username = regUsernameInput.text.Trim();
        string Rpassword = regPasswordInput.text.Trim();
        
        if (string.IsNullOrEmpty(username))
        {
            ShowError("请输入注册用户名");
            return;
        }
        if (string.IsNullOrEmpty(Rpassword))
        {
            ShowError("请输入注册密码");
            return;
        }

                // 1. 封装登录数据到 LoginActive
        UserInfoDataEntity userInfo = new UserInfoDataEntity();
        userInfo.userDataEntity.account = username;
        userInfo.userDataEntity.password = Rpassword;
        userInfo.userAction = 4;
 
        try
        {
            // 2. 使用 Protobuf 序列化数据（适配你的 ProtobufHelper）
            byte[] loginBytes = userInfo.toByte(); // 调用你定义的序列化方法
            
            // 3. 通过 UDP 发送数据（指定 opcode，需与服务器约定登录指令的 opcode）
            bool sendSuccess = udpClient.SendData(loginBytes, 10);

            if (!sendSuccess)
            {
                ShowError("发送失败，请检查网络状态");
            }
            else
            {
                ShowError("登录请求已发送，正在验证...");
                regErrorText.color = Color.yellow; // 提示颜色区分
            }
        }
        catch (Exception ex)
        {
            ShowError($"数据处理失败：{ex.Message}");
            Debug.LogError($"登录数据序列化/发送失败：{ex}");
        }
    }

    // 处理服务器返回的响应数据
    private void OnReceiveServerData(ClinetReceivePacket packet)
    {
        // 根据服务器返回的 opcode 判断是否是登录响应
        // 假设登录响应的 opcode 为 0x12（与服务器约定）
        if (packet.payload.ToArray()[0]==1)
        {
            try
            {
                // 反序列化服务器返回的数据（假设服务器返回 LoginActive 结构，包含错误信息）
                LoginActive response = ProtobufHelper.DederializerFromByte<LoginActive>(packet.payload.ToArray());

                // 检查服务器返回的错误信息
                if (response.systemError != null && !string.IsNullOrEmpty(response.systemError.errorMsg))
                {
                    ShowError($"登录失败：{response.systemError.errorMsg}");
                }
                else
                {
                    // 登录成功，跳转到主场景
                    ShowError("登录成功，正在进入游戏...");
                    regErrorText.color = Color.green;
                    SceneLoader.Instance.LoadMainScene(); // 延迟跳转，给玩家提示时间
                }
            }
            catch (Exception ex)
            {
                ShowError($"解析响应失败：{ex.Message}");
                Debug.LogError($"登录响应解析失败：{ex}");
            }
        }
    }

    // 服务器断开连接时处理
    private void OnServerDisconnect()
    {
        ShowError("与服务器断开连接，请重试");
    }
    private void ShowError(string message)
    {
        regErrorText.text = message;
        regErrorText.color = Color.red;
    }
    public void hideError_Re()
    {
        regErrorText.text = null;
        regErrorText.color = Color.white;
    }
}
