using ProtoBuf;

namespace DataUnit
{
    [ProtoContract]
    /// <summary>
    /// 用户信息类
    /// <summary>
    public class LoginDataEntity
    {
        /// <summary>
        /// 账号
        /// </summary>
        [ProtoMember(1)]
        public string account;

        /// <summary>
        /// 密码
        /// </summary>
        [ProtoMember(2)]
        public string password;
        /// <summary>
        /// 版本号
        /// </summary> 
        [ProtoMember(3)]
        public int version = 1000;
        /// <summary>
        /// 设备信息
        /// </summary>
        [ProtoMember(4)]
        public string deviceID;

        /// <summary>
        /// 平台返回的用户ID号
        /// </summary>
        [ProtoMember(5)]
        public string userID;

    }
    /// <summary>
    /// 登录或注册
    /// </summary>
    [ProtoContract]

    public class LoginActive //: LoginDataEntity
    {
        public class LoginActiveType
        {
            public const int login = 0;
            public const int register = 1;
            public const int logout = 2;
            public const int modifyPWD = 3;
        }
        /// <summary>
        /// 主类
        /// </summary>
        [ProtoMember(1)]
        public LoginDataEntity LoginDataEntity = new LoginDataEntity();
        /// <summary>
        /// 操作类型
        /// </summary>
        [ProtoMember(2)]
        public int loginActionType = LoginActiveType.login;
        /// <summary>
        /// 错误头+-jvv
        /// </summary>
        [ProtoMember(3)]
        public SystemError systemError = new SystemError();


        public byte code = (byte)PublicInfo.loginDataEntityCode;
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }

    }

}

