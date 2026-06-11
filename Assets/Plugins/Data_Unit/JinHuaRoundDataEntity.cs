using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using ProtoBuf;
/*
namespace DataUnit
{

    public class RoundUserActive
    {
        /// <summary>
        /// 跟牌
        /// </summary>
        public const byte follow = 01;
        /// <summary>
        /// 比牌
        /// </summary>
        public const byte match = 02;
        /// <summary>
        /// 弃牌
        /// </summary>
        public const byte disCard = 03;
        public const byte allowUserOperat = 04;
        public const byte timeOut = 05;
    }
    public class RoundUserState
    {   /// <summary>
        /// 托管
        /// </summary>
        public const byte afk = 10;
        /// <summary>
        /// 离开
        /// </summary>
        public const byte exitRoom = 11;
    }
    [ProtoContract]
    public class JinHuaRoundStart
    {
        public byte code = (byte)PublicInfo.jinHuaRoundStartCode;

        /// <summary>
        /// 操作的ID
        /// </summary>
        [ProtoMember(1)]
        public int operationUserID;


        /// <summary>
        /// 操作的ID剩余时间
        /// </summary>
        [ProtoMember(2)]
        public int operationTime;

        /// <summary>
        /// 底金
        /// </summary>
        [ProtoMember(3)]
        public int pourbottom;

        /// <summary>
        /// 房间ID
        /// </summary>
        [ProtoMember(4)]
        public int roomID;

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }
    [ProtoContract]
    public class JinHuaRoundLookCard
    {
        public byte code = (byte)PublicInfo.jinHuaRoundLookCardCode;

        /// <summary>
        /// 操作的ID
        /// </summary>
        [ProtoMember(1)]
        public int OperationUserID;


        /// <summary>
        /// 扑克列表
        /// </summary>
        [ProtoMember(2)]
        public byte[] cardList;

        /// <summary>
        /// 操作的ID剩余时间
        /// </summary>
        [ProtoMember(3)]
        public int roomID;

        /// <summary>
        /// 操作的ID剩余时间
        /// </summary>
        [ProtoMember(4)]
        public int result;

        /// <summary>
        /// 错误信息
        /// </summary>
        [ProtoMember(5)]
        public String errorMsg;

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class JinHuaRoundUserAction
    {
        public byte code = (byte)PublicInfo.jinHuaRoundUserActionCode;

        /// <summary>
        /// 操作的ID
        /// </summary>
        [ProtoMember(1)]
        public int operationUserID;


        /// <summary>
        /// 扑克列表
        /// </summary>
        [ProtoMember(2)]
        public byte operationType;

        /// <summary>
        /// 操作的金额
        /// </summary>
        [ProtoMember(3)]
        public int goldCoinNumber;

        /// <summary>
        /// 被开牌用户的ID号
        /// </summary>
        [ProtoMember(4)]
        public int matchedUserID;

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class JinHuaRoundUserActionRe// : SystemReHead
    {
        public byte code = (byte)PublicInfo.jinHuaRoundUserActionReCode;

        /// <summary>
        /// 操作的ID
        /// </summary>
        [ProtoMember(1)]
        public int operationUserID;


        /// <summary>
        /// 扑克列表
        /// </summary>
        [ProtoMember(2)]
        public byte operationType;

        /// <summary>
        /// 操作的金额
        /// </summary>
        [ProtoMember(3)]
        public int goldCoinNumber;

        /// <summary>
        /// 房间现在的底金值
        /// </summary>
        [ProtoMember(4)]
        public int pourbottom;
        /// <summary>
        /// 主类
        /// </summary>
        [ProtoMember(5)]
        public SystemReHead systemReHead = new SystemReHead();
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }


    [ProtoContract]
    public class JinHuaRoundUserActionBroadCast
    {
        public byte code = (byte)PublicInfo.jinHuaRoundUserActionBroadCastCode;

        /// <summary>
        /// 操作的ID
        /// </summary>
        [ProtoMember(1)]
        public int operationUserID;


        /// <summary>
        /// 扑克列表
        /// </summary>
        [ProtoMember(2)]
        public byte operationType;

        /// <summary>
        /// 操作的金额
        /// </summary>
        [ProtoMember(3)]
        public int goldCoinNumber;

        /// <summary>
        /// 被开牌用户的ID号
        /// </summary>
        [ProtoMember(4)]
        public int matchedUserID;

        /// <summary>
        /// 赢的玩家ID号
        /// </summary>
        [ProtoMember(5)]
        public int winUserID;

        /// <summary>
        /// 现在应该操作的玩家ID号
        /// </summary>
        [ProtoMember(6)]
        public int nextoperationUserID;

        /// <summary>
        /// 操作的ID剩余时间
        /// </summary>
        [ProtoMember(7)]
        public int operationTime;

        /// <summary>
        /// 房间现在的底金值
        /// </summary>
        [ProtoMember(8)]
        public int pourbottom;

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class JinHuaRoundOverUserInfo
    {
        [ProtoMember(1)]
        public int userID;

        [ProtoMember(2)]
        public string userName;
        [ProtoMember(3)]
        public List<byte> cardlist;

        [ProtoMember(4)]
        public int winGoldCoin;
    }

    [ProtoContract]
    public class JinHuaRoundOverBroadCast
    {
        public byte code = (byte)PublicInfo.jinHuaRoundOverBroadCastCode;
        /// <summary>
        /// 赢的玩家ID号
        /// </summary>
        [ProtoMember(1)]
        public int winUserID;
        /// <summary>
        /// 扑克列表
        /// </summary>
        [ProtoMember(2)]
        public List<JinHuaRoundOverUserInfo> jinHuaRoundOverUserInfos;
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }
    }
    */
