using ProtoBuf;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace DataUnit
{
    [ProtoContract]
    public class SystemError
    {
        public byte code =(byte)PublicInfo.systemErrorCode;


        /// <summary>
        /// 登录结果0 为成功
        /// </summary>
        [ProtoMember(1)]
        public int result = 0;

        /// <summary>
        /// 登录结果0 为成功
        /// </summary>
        [ProtoMember(2)]
        public String errorMsg;

        [ProtoMember(3)]
        public int errorType = SystemErrorType.warring;

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }
    public class SystemErrorType
    {
        /// <summary>
        /// 服务器错误,要求退出游戏
        /// </summary>
        public const int exitGame = 01;

        /// <summary>
        /// 服务器错误,要求重新登录
        /// </summary>
        public const int requireReLogin = 02;
        /// <summary>
        /// 服务器错误,要求重新登录
        /// </summary>
        public const int requireReJoinRoom = 03;
        public const int warring = 04;
    }
}
