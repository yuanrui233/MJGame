using ProtoBuf;
using System;
using System.Collections.Generic;

namespace DataUnit
{
    //用户信息实体
    [ProtoContract]
    public class UserDataEntity
    {        
        /// <summary>
        /// 用户名字
        /// </summary>         
        [ProtoMember(1)]
        public string userName;

        /// <summary>
        /// 密码
        /// </summary>
        [ProtoMember(2)]
        public string password = string.Empty;

        /// <summary>
        /// 账户
        /// </summary>
        [ProtoMember(3)]
        public string account = string.Empty;       

        /// <summary>
        /// 二次密码
        /// </summary>
        [ProtoMember(4)]
        public string confirm_pwd = string.Empty; 
        
    }



    /// <summary>
    /// 用户操作类
    /// </summary>
    [ProtoContract]
    public class UserInfoDataEntity// : RoomDataEntity
    {
        public byte code = (byte)PublicInfo.userInfoDataEntityCode;

        /// <summary>
        /// 用户操作实体
        /// </summary>
        public class UserActive
        {
            public const int ask = 0;
            public const int modifyInfo = 1;        ///请求用户信息
            public const int Login = 2;          //登录
            public const int LoginResult = 3;        //登陆结果
            public const int Register = 4;       //注册
            public const int RegisterResult = 5;     //注册结果
            public const int UserInfo = 6;       ///请求用户信息
            public const int UserInfoResult = 7;     //用户信息结果
            public const int UpdateUserInfo = 8;     //更新用户信息
            public const int UpdateUserInfoResult = 9;   //更新用户信息结果
            public const int ChangePassword = 10;         //修改密码
            public const int ChangePasswordResult = 11;   //修改密码结果
            public const int Logout = 12;         //登出
            public const int LogoutResult = 13;   //登出结果
        }

        /// <summary>
        /// 主类
        /// </summary>
        [ProtoMember(1)]
        public UserDataEntity userDataEntity = new UserDataEntity();
        /// <summary>
        /// 操作类型
        /// </summary>
        [ProtoMember(2)]
        public int userAction = UserActive.ask;
        /// <summary>
        /// 错误头
        /// </summary>
        [ProtoMember(3)]
        public SystemError systemError = new SystemError();

        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class UserGoldCoinT
    {
        /// <summary>
        /// 金币类型
        /// </summary>
        [ProtoMember(1)]
        public int goldCoinType = 0;
        /// <summary>
        /// 金币数量
        /// </summary>
        [ProtoMember(2)]
        public int goldCoinNumber = 0;
        /// <summary>
        /// 金币名称
        /// </summary>
        [ProtoMember(3)]
        public string goldCoinName = " 积分";
    }

    [ProtoContract]
    public class UserGoldChangeList
    {
        /// <summary>
        /// 金币类型
        /// </summary>
        [ProtoMember(1)]
        public int goldCoinType = 0;

        /// <summary>
        /// 金币名称
        /// </summary>
        [ProtoMember(2)]
        public string goldCoinName ;

        /// <summary>
        /// 变动数量
        /// </summary>
        [ProtoMember(3)]
        public int changeNumber = 0; //变动数量

        /// <summary>
        /// 备注
        /// </summary>
        [ProtoMember(4)]
        public string remark = string.Empty; //备注

        /// <summary>
        /// 变动时间
        /// </summary>
        [ProtoMember(5)]
        public DateTime changeTime = DateTime.Now; //变动时间
    }

}