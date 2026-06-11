using ProtoBuf;
using System;
using System.Collections.Generic;

namespace DataUnit
{//按功能划分：创建房间 创建房间返回 加入房间 加入房间返回 玩家准备/取消准备 
    [ProtoContract]
    public class RoomDataEntity
    {
        /// <summary>
        /// 房间号码
        /// </summary>
        [ProtoMember(1)]
        public int roomID;
        /// <summary>
        ///房间名称 
        /// </summary>
        [ProtoMember(2)]
        public string roomName;
        /// <summary>
        /// 房间密码
        /// </summary>
        [ProtoMember(3)]
        public string roomPassword;
        /// <summary>
        /// 游戏选型扎金花01 四川麻将02 牛牛03 地主04
        /// </summary>
        public class RoomType
        {
            public const byte JinHua = 01;
            public const byte MaJiang = 02;
            public const byte NiuNiu = 03;
            public const byte Dizhu = 04;
        }
        [ProtoMember(4)]
        public int roomType;
        /// <summary>
        /// 房间代币类型 01金币 1000积分
        /// </summary>
        [ProtoMember(5)]
        public int coinType;
        /// <summary>
        /// 最多允许的玩家数量
        /// </summary>
        [ProtoMember(6)]
        public int maxPlayer;

        /// <summary>
        /// 最少开局的玩家数量
        /// </summary>
        [ProtoMember(7)]
        public int minPlayer;

        /// <summary>
        /// 底金起值
        /// </summary>
        [ProtoMember(8)]
        public int roomMinCoin;
        /// <summary>
        /// 房主ID
        /// </summary>
        [ProtoMember(9)]
        public int roomMasterID;
        /// <summary>
        /// 最大局数
        /// </summary>
        [ProtoMember(10)]
        public int maxRounds;
        public class RoomState
        {
            public const byte readying = 0;
            public const byte gaming = 1;
        }
        /// <summary>
        /// 房间状态 1.readying 2.gaming
        /// </summary>
        [ProtoMember(11)]
        public int roomState;
    }


    [ProtoContract]

    public class RoomCJ //creat or join
    {
        private byte code = (byte)PublicInfo.roomCreatOrJoinCode;
        /// <summary>
        /// 主类
        /// </summary>
        [ProtoMember(1)]
        public RoomDataEntity roomDataEntity = new RoomDataEntity();
        /// <summary>
        /// 房间操作类型
        /// </summary>
        [ProtoMember(2)]
        public int roomAction;

        public class roomActive
        {
            public const int creat = 1;
            public const int join = 2;
            public const int exit = 3;

            /*    public const int creatRe = 4;
                  public const int joinRe = 5;
                  public const int exitRe = 6;
              */
        }

        [ProtoMember(3)]
        public SystemError systemError = new SystemError();

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]

    public class RoomUser
    {
        private byte code = (byte)PublicInfo.roomUserCode;
        /// <summary>
        /// 主类
        /// </summary>
        [ProtoMember(1)]
        public RoomDataEntity roomDataEntity = new RoomDataEntity();
        /// <summary>
        /// 房间操作类型
        /// </summary>
        [ProtoMember(2)]
        public int roomUserAction;

        /// <summary>
        /// 玩家信息
        /// </summary>
        [ProtoMember(3)]
        public RoomUserInfo roomUserInfo = new RoomUserInfo();
        /// <summary>
        /// 玩家信息表
        /// </summary>
        [ProtoMember(4)]
        public List<RoomUserInfo> roomUserInfos = new List<RoomUserInfo>();

        public class roomWaitingActive
        {
            public const int setting = 1;//房主改变及其他各项设定改变
            public const int roomInfo = 2;//查询和反馈
            public const int roomUserInfoList = 3;//接收
            public const int roomUserInfo = 4;//接收 或者改变自身状态
                                              // public const int status = 5;// 改变自身准备、取消准备和离开等状态
        }

        [ProtoMember(5)]
        public SystemError systemError = new SystemError();

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }


    [ProtoContract]
    public class RoomUserInfo
    {
        /// <summary>
        /// 用户ID
        /// </summary>
        [ProtoMember(1)]
        public UserDataEntity userDataEntity = new UserDataEntity();
        /// <summary>
        /// 用户名
        /// </summary>
        [ProtoMember(2)]
        public int seatIndex;
        /// <summary>
        /// 用户状态,是否准备好 加入房间等等
        /// </summary>
        [ProtoMember(3)]
        public byte roomUserState;

        public class RoomUserInfoState
        {
            public const byte ready = 1;
            public const byte cancelReady = 2;
            public const byte exitRoom = 3;//不可主动申请
        }
    }

    [ProtoContract]
    public class RoomTalk
    {
        public byte code = (byte)PublicInfo.roomTalkCode;
        /// <summary>
        /// 用户ID
        /// </summary>
        [ProtoMember(1)]
        public RoomTalkEntity roomTalkEntity = new RoomTalkEntity();
        /// <summary>
        /// 用户名
        /// </summary>
        [ProtoMember(2)]
        public RoomUserInfo roomUserInfo = new RoomUserInfo();
        /// <summary>
        /// 错误反馈
        /// </summary>
        [ProtoMember(3)]
        public SystemError systemError = new SystemError();

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    /// <summary>
    /// 语音及文字发送
    /// </summary>
    [ProtoContract]
    public class RoomTalkEntity
    {

        /// <summary>
        /// 发送的文字字符串
        /// </summary>
        [ProtoMember(1)]
        public string talkDataEntity;
        /// <summary>
        /// 预制语句序列号
        /// </summary>
        [ProtoMember(2)]
        public int preStatementNum;
        /// <summary>
        /// 语音实体
        /// </summary>
        [ProtoMember(3)]
        public byte[] voice;
        /// <summary>                             
        /// 语音实体                            
        /// </summary>
        [ProtoMember(4)]
        public int emojiNum;
        /// </summary>
        /// 类型1：字符串 类型2：预制语句 类型3：语音实体  和 类型4：表情号
        ///1 2 4 8 
        /// </summary>
        [ProtoMember(5)]
        public int type = 0;//为功能合 0001 + 0010 +0100+1000  解码 与 0001 0010 0100 1000
    }
}
