using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DataUnit;
using dataUnit.SimpleUDP;
using UnityEngine.SceneManagement;

public class HallButtonManager1 : MonoBehaviour
{
    // UI组件引用（需在Unity Inspector中赋值）
    [SerializeField] private HallUIManager uihallManager;
    [SerializeField] private InputField roomIDInput;         // 房间ID输入框
    [SerializeField] private InputField roomNameInput;       // 房间名称输入框
    [SerializeField] private InputField roomPasswordInput;   // 房间密码输入框
    [SerializeField] private InputField maxPlayerInput;      // 最大玩家数输入框
    [SerializeField] private InputField minPlayerInput;      // 最少开局玩家数输入框
    [SerializeField] private InputField roomMinCoinInput;    // 底金起值输入框
    [SerializeField] private InputField maxRoundsInput;      // 最大局数输入框
    [SerializeField] private InputField coinTypeInput;       // 代币类型输入框（01金币/1000积分）
    [SerializeField] private Text tipText;                   // 提示文本
    //[SerializeField] private string roomSceneName = "RoomCreate"; // 房间场景名

    [SerializeField] private Button croomButton;
    [SerializeField] private Button backButton;
    [SerializeField] private Button confirmButton; 
    
    // 游戏类型Toggle（需在Inspector中分别赋值）
    [SerializeField] private Toggle jinHuaToggle;   // 扎金花
    [SerializeField] private Toggle maJiangToggle;  // 四川麻将
    [SerializeField] private Toggle niuNiuToggle;   // 牛牛
    [SerializeField] private Toggle diZhuToggle;    // 地主

    // 存储所有Toggle的引用（自动收集）
    private List<Toggle> allToggles = new List<Toggle>();
    
    // 超时时间（秒）
    float timeout = 10f; 
    float timer = 0f;
    
    void Start()
    {
        // 自动收集当前物体下的所有Toggle（包括子物体）
        Toggle[] toggles = GetComponentsInChildren<Toggle>(true);
        allToggles.AddRange(toggles);
        croomButton.onClick.AddListener(ShowCreateRoom);
        backButton.onClick.AddListener(OnBackButtonClick);
        confirmButton.onClick.AddListener(OnConfirmButtonClick);
    }

    private void OnConfirmButtonClick()
    {
        OnSubmitCreateRoom();
    }

    private void OnBackButtonClick()
    {
        // 清空提示文本
        tipText.text = "";
        // 隐藏创建房间弹窗
        HideRoomUI();
    }

    // 显示创建房间UI
    public void ShowCreateRoom()
    {
        uihallManager.ShowCreateRoomUI();
        ResetForm(); // 重置表单数据
    }

    // 隐藏房间UI
    public void HideRoomUI()
    {
        uihallManager.HideRoomUI();
    }

    // 提交创建房间请求
    public void OnSubmitCreateRoom()
    {
        // 1. 验证表单数据有效性
        if (!ValidateForm()) return;
        // //收集信息
        // PB.roomCJ = new RoomCJ();
        // //Debug.Log(roomIDInput.text);
        // PB.roomCJ.roomDataEntity.roomID = int.Parse(roomIDInput.text);
        
        // 2. 收集房间数据并封装协议
        RoomCJ createReq = BuildCreateRoomRequest();
        if (createReq == null)
        {
            tipText.text = "数据封装失败，请重试";
            return;
        }
        
        // 3. 发送创建请求
        byte[] sendData = createReq.toByte();
        bool isSendSuccess = MyUdpClient.Instance.SendData(sendData, 10);

        if (isSendSuccess)
        {
            tipText.text = "正在创建房间...";
            StartCoroutine(WaitCreateResult()); // 等待服务器响应
            Debug.LogError("111111111");
        }
        else
        {
            tipText.text = "发送失败，请检查网络状态";
        }
    }

    // 验证表单数据
    private bool ValidateForm()
    {
        // 验证房间ID
        if (string.IsNullOrEmpty(roomIDInput.text) || !int.TryParse(roomIDInput.text, out _))
        {
            tipText.text = "请输入有效的房间ID（数字）";
            return false;
        }

        // 验证房间名称
        if (string.IsNullOrEmpty(roomNameInput.text))
        {
            tipText.text = "请输入房间名称";
            return false;
        }

        // 验证游戏类型选择
        if (!jinHuaToggle.isOn && !maJiangToggle.isOn && !niuNiuToggle.isOn && !diZhuToggle.isOn)
        {
            tipText.text = "请选择游戏类型";
            return false;
        }

        // 验证最大玩家数
        if (string.IsNullOrEmpty(maxPlayerInput.text) || !int.TryParse(maxPlayerInput.text, out int maxPlayer) || maxPlayer <= 0)
        {
            tipText.text = "请输入有效的最大玩家数（正整数）";
            return false;
        }

        // 验证最少开局玩家数
        if (string.IsNullOrEmpty(minPlayerInput.text) || !int.TryParse(minPlayerInput.text, out int minPlayer) || minPlayer <= 0 || minPlayer > maxPlayer)
        {
            tipText.text = "请输入有效的最少开局数（1~最大玩家数）";
            return false;
        }

        // 验证底金起值
        if (string.IsNullOrEmpty(roomMinCoinInput.text) || !int.TryParse(roomMinCoinInput.text, out int minCoin) || minCoin < 0)
        {
            tipText.text = "请输入有效的底金起值（非负整数）";
            return false;
        }

        // 验证最大局数
        if (string.IsNullOrEmpty(maxRoundsInput.text) || !int.TryParse(maxRoundsInput.text, out int maxRounds) || maxRounds <= 0)
        {
            tipText.text = "请输入有效的最大局数（正整数）";
            return false;
        }

        // 验证代币类型
        if (string.IsNullOrEmpty(coinTypeInput.text) || !int.TryParse(coinTypeInput.text, out _))
        {
            tipText.text = "请输入有效的代币类型（01金币/1000积分）";
            return false;
        }

       
        return true;
    }

    // 构建创建房间请求协议
    private RoomCJ BuildCreateRoomRequest()
    {
        try
        {
            // 1. 构建房间数据实体
            RoomDataEntity roomData = new RoomDataEntity
            {
                roomID = int.Parse(roomIDInput.text),
                roomName = roomNameInput.text,
                roomPassword = roomPasswordInput.text,
                roomType = GetSelectedGameType(), // 获取选中的游戏类型
                coinType = int.Parse(coinTypeInput.text),
                maxPlayer = int.Parse(maxPlayerInput.text),
                minPlayer = int.Parse(minPlayerInput.text),
                roomMinCoin = int.Parse(roomMinCoinInput.text),
                maxRounds = int.Parse(maxRoundsInput.text),
                roomState = RoomDataEntity.RoomState.readying, // 初始状态为准备中
                // 房主ID：当前示例中UserDataEntity无userID，暂用账户名哈希值替代（实际需补充用户唯一ID）
                roomMasterID = PB.userInfo?.userDataEntity?.account.GetHashCode() ?? 0 
            };

            // 2. 构建房间操作请求
            RoomCJ roomReq = new RoomCJ
            {
                roomDataEntity = roomData,
                roomAction = RoomCJ.roomActive.creat, // 标记为创建房间操作
                systemError = new SystemError() // 初始化错误信息
            };

            // 保存到全局变量
            PB.roomCJ = roomReq;
            return roomReq;
        }
        catch (System.Exception ex)
        {
            Debug.LogError($"构建请求失败：{ex.Message}");
            return null;
        }
    }

    // 获取选中的游戏类型（映射到RoomType常量）
    private int GetSelectedGameType()
    {
        if (jinHuaToggle.isOn) return RoomDataEntity.RoomType.JinHua;
        if (maJiangToggle.isOn) return RoomDataEntity.RoomType.MaJiang;
        if (niuNiuToggle.isOn) return RoomDataEntity.RoomType.NiuNiu;
        if (diZhuToggle.isOn) return RoomDataEntity.RoomType.Dizhu;
        return -1; // 理论上不会触发（验证环节已处理）
    }

    private IEnumerator WaitCreateResult()
{
    Debug.LogError("2222222");

    while (timer < timeout)
    {
        // 从UDP客户端获取响应数据
        ClinetReceivePacket response = MyUdpClient.Instance?.GetData();
        
        // 先检查response是否为null
        if (response != null)
        {
            Debug.Log(response);
            Debug.Log(" " + response.operateCode + " ");
            
            // 再检查操作码
            if (response.operateCode == 0x20)
            {
                Debug.LogError("3333333");
                Byte[] by = response.payload.ToArray();
                
                // 检查payload是否为空
                if (by != null && by.Length > 0)
                {
                    Debug.LogError(by[0]);
                    // 解析响应数据
                    RoomCJ result = ProtobufHelper.DederializerFromByte<RoomCJ>(by);
                    if (result != null)
                    {
                        // 注意：这里原逻辑判断反了，已修正
                        tipText.text = "房间创建成功！正在进入房间...";
                            PB.roomCJ = result;
                            yield return new WaitForSeconds(1f);
                            SceneManager.LoadScene("RoomCreate");

                    }
                    else
                    {
                        tipText.text = "创建失败：响应数据解析错误";
                    }
                    yield break;
                }
                else
                {
                    Debug.LogError("响应数据为空");
                }
            }
        }
        else
        {
            // 可以添加日志查看空响应的频率
            // Debug.Log("当前没有收到响应数据");
        }

        timer += Time.deltaTime;
        yield return null;
    }

    // 超时处理
    if (tipText != null) // 确保tipText已赋值
    {
        tipText.text = "请求超时，请检查网络后重试";
    }
}

    // 重置表单数据
    private void ResetForm()
    {
        roomIDInput.text = "";
        
        // 自动填充房间名称：玩家名 + "的房间"
        string defaultRoomName = GetDefaultRoomName();
        roomNameInput.text = defaultRoomName;
        
        roomPasswordInput.text = "";
        maxPlayerInput.text = "4"; // 默认值
        minPlayerInput.text = "2"; // 默认值
        roomMinCoinInput.text = ""; // 默认值
        maxRoundsInput.text = ""; // 默认值
        coinTypeInput.text = ""; // 默认金币类型
        tipText.text = "";

        // 重置游戏类型选择
        jinHuaToggle.isOn = false;
        maJiangToggle.isOn = false;
        niuNiuToggle.isOn = false;
        diZhuToggle.isOn = false;
    }
    
    // 获取默认房间名称（玩家名+的房间）
    private string GetDefaultRoomName()
    {
        // 从全局用户信息中获取玩家名
        string playerName = PB.userInfo?.userDataEntity?.userName;
        
        // 如果玩家名为空，使用默认名称
        if (string.IsNullOrEmpty(playerName))
        {
            return "我的房间"; // 备选默认名称
        }
        
        return $"{playerName}的房间";
    }

}