using System;
using ProtoBuf;

namespace DataUnit
{


    [ProtoContract]

    public class MahjongRoundEntity
    {
        /// <summary>
        /// 剩余牌数
        /// </summary>
        [ProtoMember(1)]
        public int lastcardsNum;

        /// <summary>
        /// 剩余秒数
        /// </summary>
        [ProtoMember(2)]
        public int opTimeSeconds;
    }

    [ProtoContract]
    public class MaJiangRoundStartOrE
    {
        public byte code = (byte)PublicInfo.MJRoundSECode;
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(1)]
        public int bankerID;
        [ProtoMember(2)]

        public MahjongRoundEntity mJroundEntity = new MahjongRoundEntity();

        public class MJSEActive
        {
            public const int start = 1;

            public const int end = 2;

        }
        [ProtoMember(3)]
        public int MJAction;
        [ProtoMember(4)]
        public int[] cardList;
        [ProtoMember(5)]
        public SystemError systemError = new SystemError();
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class MaJiangRoundSTCards
    {
        public byte code = (byte)PublicInfo.MJRoundSTCode;

        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(1)]
        public MahjongRoundEntity mJroundEntity = new MahjongRoundEntity();
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(2)]
        public RoomUserInfo roomUserInfo = new RoomUserInfo();

        public class MJUserActive
        {
            public const int sendCard = 1;

            public const int takeOutCard = 2;
        }
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(3)]
        public int STaction;
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(4)]
        public int card;
        [ProtoMember(5)]
        public SystemError systemError = new SystemError();
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
    }

    [ProtoContract]
    public class MaJiangRoundSpecialAC
    {
        public byte code = (byte)PublicInfo.MJRoundSACCode;
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(1)]
        public MahjongRoundEntity mJroundEntity = new MahjongRoundEntity();
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(2)]
        public RoomUserInfo roomUserInfo = new RoomUserInfo();
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(3)]
        public int card;

        public class MJRoundSlActive
        {
            public const int serverToC = 1;

            public const int boardCast = 2;

            public const int CToServer = 3;
        }
        /// <summary>
        /// 
        /// </summary>
        [ProtoMember(4)]
        public int action;
        /// <summary>
        /// 当action为服务器=》客户端的时候，为所有可能的specialActive的和值
        /// </summary>
        [ProtoMember(5)]
        public int specialAction;

        [ProtoMember(6)]
        public SystemError systemError = new SystemError();
        public byte[] toByte()
        {
            return ProtobufHelper.SerializerToByte(this, code);
        }
        public class MaJiangRoundSpecialActive
        {
            /// <summary>
            /// 杠牌
            /// </summary>
            public const int gang = 01;
            /// <summary>
            /// 碰牌
            /// </summary>
            public const int peng = 02;
            /// <summary>
            /// 过牌
            /// </summary>
            public const int guo = 4;
            /// <summary>
            /// 胡牌
            /// </summary>
            public const int hu = 8;
            /// <summary>
            /// 自摸
            /// </summary>
            public const int zimo = 16;
            /// <summary>
            /// 暗杠
            /// </summary>
            public const int anggang = 32;
            /// <summary>
            /// 抢胡
            /// </summary>
            public const int qianghu = 64;
            /// <summary>
            /// 缺万
            /// </summary>
            public const int wan = 128;
            /// <summary>
            /// 缺筒
            /// </summary>
            public const int tong = 256;
            /// <summary>
            /// 缺条
            /// </summary>
            public const int tiao = 512;
        }
    }

}