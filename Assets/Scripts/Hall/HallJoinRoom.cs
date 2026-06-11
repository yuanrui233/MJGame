using System;
using System.Collections;
using System.Collections.Generic;
using DataUnit;
using dataUnit.SimpleUDP;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class HallJoinRoom : MonoBehaviour
{ 
    [SerializeField] private InputField roomIDInput;         // 房间ID输入框
    [SerializeField] private InputField passwordInput;       // 新增：房间密码输入框（可选，没有则删除）
    [SerializeField] private Button confirmButton;
    [SerializeField] private Text tipText;                   // 提示文本
    
    float timeout = 10f; 
    float timer = 0f;
    private bool isWaitingResponse = false; // 防止重复点击

    private void Start()
    {
        confirmButton.onClick.AddListener(OnConfirmButtonClick);
        // 若有密码输入框，默认隐藏（需要时再通过UI按钮显示，没有则删除这行）
        if (passwordInput != null) passwordInput.gameObject.SetActive(false);
    }
    
    public void OnConfirmButtonClick()
    {
        if (isWaitingResponse)
        {
            tipText.text = "正在处理中，请稍候...";
            return;
        }

        // 1. 先验证输入合法性
        if (string.IsNullOrEmpty(roomIDInput.text))
        {
            tipText.text = "请输入房间ID";
            return;
        }
        // 验证房间ID是有效数字（避免输入字母/符号）
        if (!int.TryParse(roomIDInput.text, out int roomID) || roomID <= 0)
        {
            tipText.text = "房间ID必须是正整数";
            return;
        }

        // 2. 构建加入房间请求（复用你原有的PB全局类）
        RoomCJ joinReq = BuildJoinRoomRequest();
        if (joinReq == null)
        {
            tipText.text = "数据封装失败，请重试";
            return;
        }

        // 3. 发送请求
        byte[] sendData = joinReq.toByte();
        bool isSendSuccess = MyUdpClient.Instance.SendData(sendData, 10);
        if (isSendSuccess)
        {
            tipText.text = "正在加入房间...";
            isWaitingResponse = true;
            timer = 0f; // 重置计时器
            StartCoroutine(WaitJoinResult());
            Debug.Log("加入房间请求已发送");
        }
        else
        {
            tipText.text = "发送失败，请检查网络";
        }
    }

    // 构建加入房间请求（核心：操作类型设为join，携带房间ID和密码）
    private RoomCJ BuildJoinRoomRequest()
    {
        try
        {
            RoomDataEntity roomData = new RoomDataEntity
            {
                roomID = int.Parse(roomIDInput.text),
                // 若有密码输入框，则携带密码；没有则传空字符串
                roomPassword = passwordInput != null ? passwordInput.text.Trim() : ""
            };

            RoomCJ roomReq = new RoomCJ
            {
                roomDataEntity = roomData,
                roomAction = RoomCJ.roomActive.join, // 关键：标记为“加入”操作（不是创建）
                systemError = new SystemError() // 初始化错误对象，方便服务器返回错误
            };

            // 存入全局PB类，后续其他脚本可直接获取
            PB.roomCJ = roomReq;
            return roomReq;
        }
        catch (Exception ex)
        {
            Debug.LogError($"构建请求失败：{ex.Message}");
            return null;
        }
    }

    // 等待服务器响应（核心：处理加入成功/失败、超时）
    private IEnumerator WaitJoinResult()
    {
        while (timer < timeout)
        {
            // 从UDP客户端获取服务器返回的数据
            ClinetReceivePacket response = MyUdpClient.Instance?.GetData();
            if (response != null)
            {
                // 验证操作码（必须和服务器约定的“房间操作响应码”一致，比如你原代码的0x20）
                if (response.operateCode == 0x20)
                {
                    byte[] responseData = response.payload.ToArray();
                    if (responseData != null && responseData.Length > 0)
                    {
                        // 解析服务器返回的RoomCJ数据
                        RoomCJ result = ProtobufHelper.DederializerFromByte<RoomCJ>(responseData);
                        if (result != null)
                        {
                            // 加入成功：更新全局PB数据，跳转到房间场景
                                tipText.text = "加入成功！正在进入房间...";
                                PB.roomCJ = result; // 保存服务器返回的完整房间数据（比如房间类型、最大人数）
                                yield return new WaitForSeconds(1f); // 给用户看提示的时间
                                // 跳转到房间场景（注意：场景名要和你项目里的一致，比如“RoomScene”）
                                SceneManager.LoadScene("RoomCreate");
                            
                            isWaitingResponse = false; // 重置等待状态
                            yield break; // 结束协程
                        }
                        else
                        {
                            tipText.text = "加入失败：服务器数据解析错误";
                            isWaitingResponse = false;
                            yield break;
                        }
                    }
                    else
                    {
                        Debug.LogError("服务器返回空数据");
                    }
                }
            }

            timer += Time.deltaTime;
            yield return null; // 每帧检查一次
        }

        // 超时处理
        tipText.text = "加入超时，请检查网络或重试";
        isWaitingResponse = false;
    }

    //如果需要“显示/隐藏密码框”的功能，添加这个方法（比如UI按钮调用）
    public void TogglePasswordInput(bool isShow)
    {
        if (passwordInput != null) passwordInput.gameObject.SetActive(isShow);
    }
}
