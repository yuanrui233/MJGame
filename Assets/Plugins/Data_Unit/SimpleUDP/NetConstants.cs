using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace dataUnit.SimpleUDP
{
    /// <summary>
    /// Network constants. Can be tuned from sources for your purposes.
    /// </summary>
    public static class NetConstants
    {
        //can be tuned
        public const int DefaultWindowSize = 64;
        public const int SocketBufferSize = 1024 * 1024; //1mb
        public const int SocketTTL = 255;

        public const int HeaderSize = 1;
        public const int ChanneledHeaderSize = 4;
        public const int FragmentHeaderSize = 6;
        public const int FragmentedHeaderTotalSize = ChanneledHeaderSize + FragmentHeaderSize;
        public const ushort MaxSequence = 32768;
        public const ushort HalfMaxSequence = MaxSequence / 2;

        //protocol
        internal const int ProtocolId = 13;
        internal const int MaxUdpHeaderSize = 68;
        internal const int ChannelTypeCount = 4;

        internal static readonly int[] PossibleMtu =
        {
            //576  - MaxUdpHeaderSize minimal (RFC 1191)
            1024,                    //most games standard
            1232 - MaxUdpHeaderSize,
            1460 - MaxUdpHeaderSize, //google cloud
            1472 - MaxUdpHeaderSize, //VPN
            1492 - MaxUdpHeaderSize, //Ethernet with LLC and SNAP, PPPoE (RFC 1042)
            1500 - MaxUdpHeaderSize  //Ethernet II (RFC 1191)
        };

        //peer specific
        public const byte MaxConnectionNumber = 4;
    }

    public class ConstData
    {


        /// <summary>
        /// 最小数据包长度
        /// </summary>
        public const int min_packet_len = 8;
        /// <summary>
        /// 心跳包发送间隔时间 5S
        /// </summary>
        public const int heartTime = 5 * 1000;

        public const ushort ServerPort = 58888;


        /// <summary>
        /// 客户端网络掉线时间 默认为11秒钟
        /// </summary>
        public const uint client_lost_timeout = 31 * 1000;


        /// <summary>
        /// 数据要求重传时间 6S 超过此时间,认为该数据包丢失,要求重传
        /// </summary>
        public const int dataResendTime = 3 * 1000;

        /// <summary>
        /// 数据包要求回应时间
        /// </summary>
        public const int data_report_time = 10 * 1000;




        /// <summary>
        /// 数据重发次数,超过这个数值认定为掉线
        /// </summary>
        public const byte data_send_retry_times = 5;

        /// <summary>
        /// 每个会话ID对应的数据包缓存数
        /// </summary>
        public const ushort dataPacketCaech = 1000;

        /// <summary>
        /// 数据包接收确认包数量
        /// </summary>
        public const ushort need_confrim_packet_number = 300;


        /// <summary>
        /// 需要确认接收到的数据包的时间间隔 默认为1分钟
        /// </summary>
        public const ushort need_confrim_packet_timespan = 60 * 1000;



        /// <summary>
        /// 检查和校验对不对
        /// </summary>
        /// <param name="bytes"></param>
        /// <returns></returns>
        public static bool CheckCheckSum(byte[] bytes)
        {
            byte chenksum = 0;
            bool r = false;
            int len = bytes.Length - 1;
            for (int i = 0; i < len; i++)
            {
                chenksum += bytes[i];
            }

            if (chenksum == bytes[bytes.Length - 1]) r = true;


            return r;
        }

        public static ulong IPEndPointToUlong(IPEndPoint iPEndPoint)
        {
            ulong result = 0;
            byte[] ip = iPEndPoint.Address.GetAddressBytes();
            if (ip.Length >= 4)
            {

                Span<byte> buffer = ip.AsSpan<byte>();
                result = MemoryMarshal.Read<uint>(buffer);
                result = result << 16;
                result = (result + (ushort)iPEndPoint.Port);
            }

            return result;
        }
    }



    /// <summary>
    /// 网络操作代码
    /// </summary>
    public enum OperateCode : byte
    {
        /// <summary>
        /// 网络层客户端登录
        /// </summary>
        login = 0x01,

        /// <summary>
        /// 服务器响应登录
        /// </summary>
        responseLogin = 0x02,

        /// <summary>
        /// 服务器要求客户端登录 客户端应该响应登录01
        /// </summary>
        askClientLoin = 3,

        /// <summary>
        /// 服务器要求客户端重连接 在IP改变的时候 
        /// </summary>
        askClientReLoin = 4,

        /// <summary>
        /// 客户端应重连接 在IP改变的时候
        /// </summary>
        requestAskClientReLoin = 5,

        /// <summary>
        /// 心跳包
        /// </summary>
        heart_packet = 0x08,

        /// <summary>
        /// 响应收到的数据包
        /// </summary>
        responseDataPacket = 9,

        /// <summary>
        /// 测网络质量
        /// </summary>
        test_speed = 0x10,

        /// <summary>
        /// 强制更新客户端SID号,服务器发给客户端的数据 服务器端不接收
        /// </summary>
        reflash_sid = 0x14,

        reportReceivesn = 0x15,

        /// <summary>
        ///会话ID 超时被清除掉了 要求客户端重新申请id 并重新开始传输
        /// </summary>
        retry_request_session_ID = 0x16,

        /// <summary>
        /// 大厅
        /// </summary>
        halllayer = 0x60,
        roomlayer = 0x80,
        roundlayer = 0xa0
    }




    public class DESHelper
    {

        /// <summary>
        ///默认密钥向量  
        /// </summary>
        private static byte[] Keys = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };


        /// <summary> 
        /// DES加密字符串 
        /// </summary> 
        /// <param name="encryptString">待加密的字符串</param> 
        /// <param name="encryptKey">加密密钥位</param> 
        /// <returns>加密成功返回加密后的字符串，失败返回源串</returns> 
        public static string EncryptDES(string encryptString, string encryptKey = "game_key")
        {
            if (String.IsNullOrEmpty(encryptKey))
            {
                encryptKey = "game_key";
            }
            string result = string.Empty;

            if (encryptKey.Length > 8)
                encryptKey = encryptKey.Substring(0, 8);
            if (encryptKey.Length < 8)
            {
                while (encryptKey.Length < 8)
                {
                    encryptKey = encryptKey + Keys[encryptKey.Length];
                }
            }

            result = _EncryptDES(encryptString, encryptKey);

            return result;

        }

        /// <summary> 
        /// DES加密字符串 
        /// </summary> 
        /// <param name="encryptString">待加密的字符串</param> 
        /// <param name="encryptKey">加密密钥,要求为8位</param> 
        /// <returns>加密成功返回加密后的字符串，失败返回源串</returns> 
        private static string _EncryptDES(string encryptString, string encryptKey)
        {
            try
            {
                byte[] rgbKey = Encoding.UTF8.GetBytes(encryptKey.Substring(0, 8));
                byte[] rgbIV = Keys;
                byte[] inputByteArray = Encoding.UTF8.GetBytes(encryptString);
                //DESCryptoServiceProvider dCSP = new DESCryptoServiceProvider();
                var dCSP = DES.Create();
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, dCSP.CreateEncryptor(rgbKey, rgbIV), CryptoStreamMode.Write);
                cStream.Write(inputByteArray, 0, inputByteArray.Length);
                cStream.FlushFinalBlock();
                return Convert.ToBase64String(mStream.ToArray());
            }
            catch
            {
                return encryptString;
            }
        }

        /// <summary> 
        /// DES解密字符串 
        /// </summary> 
        /// <param name="decryptString">待解密的字符串</param> 
        /// <param name="decryptKey">解密密钥,和加密密钥相同</param> 
        /// <returns>解密成功返回解密后的字符串，失败返源串</returns> 

        public static string DecryptDES(string decryptString, string decryptKey = "game_key")
        {
            if (String.IsNullOrEmpty(decryptKey))
            {
                decryptKey = "game_key";
            }
            string result = string.Empty;

            if (decryptKey.Length > 8)
                decryptKey = decryptKey.Substring(0, 8);
            if (decryptKey.Length < 8)
            {
                while (decryptKey.Length < 8)
                {
                    decryptKey += Keys[decryptKey.Length];
                }
            }

            result = _DecryptDES(decryptString, decryptKey);

            return result;
        }

        /// <summary> 
        /// DES解密字符串 
        /// </summary> 
        /// <param name="decryptString">待解密的字符串</param> 
        /// <param name="decryptKey">解密密钥,要求为8位,和加密密钥相同</param> 
        /// <returns>解密成功返回解密后的字符串，失败返源串</returns> 
        private static string _DecryptDES(string decryptString, string decryptKey)
        {
            try
            {
                byte[] rgbKey = Encoding.UTF8.GetBytes(decryptKey.Substring(0, 8));
                byte[] rgbIV = Keys;
                byte[] inputByteArray = Convert.FromBase64String(decryptString);
                //   DESCryptoServiceProvider DCSP = new DESCryptoServiceProvider();
                var DCSP = DES.Create();
                MemoryStream mStream = new MemoryStream();
                CryptoStream cStream = new CryptoStream(mStream, DCSP.CreateDecryptor(rgbKey, rgbIV), CryptoStreamMode.Write);
                cStream.Write(inputByteArray, 0, inputByteArray.Length);
                cStream.FlushFinalBlock();
                return Encoding.UTF8.GetString(mStream.ToArray());
            }
            catch
            {
                return decryptString;
            }
        }
    }



    internal class ReceivePacket
    {
        public byte[] Data;
        public IPEndPoint remoteEndPoint;
    }

}
