using System;
using System.Collections.Generic;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using ProtoBuf;
using System.Collections;

namespace DataUnit
{
    public class ProtobufHelper
    {
        //将对象序列化为字符串  
        public static String SerializerToString<T>(T t)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Serializer.Serialize(ms, t);
                return Encoding.UTF8.GetString(ms.ToArray());
            }
        }
        //将对象序列化为byte[]  
        public static byte[] SerializerToByte<T>(T t, byte code)
        {
            using (MemoryStream ms = new MemoryStream())
            {
                Serializer.Serialize(ms, t);

                byte[] temp = ms.ToArray();
                ms.Close();

                byte[] value = new byte[temp.Length + 1];
                value[0] = code;
                Array.Copy(temp, 0, value, 1, temp.Length);

                return value;
            }
        }
        //将对象序列化到文件  
        public static void SerializerToFile<T>(T t, string filePath)
        {
            using (var file = File.Create(filePath))
            {
                Serializer.Serialize(file, t);
            }
        }


        //将字符串转化为对象  
        public static T DederializerFromString<T>(string str)
        {
            //using作为语句，用于定义一个范围，在此范围的末尾将释放对象  
            //将字符串转化为内存流  
            using (MemoryStream ms = new MemoryStream(Encoding.UTF8.GetBytes(str)))
            {
                T obj = Serializer.Deserialize<T>(ms);
                return obj;
            }
        }
        //将byte[]转化为对象  
        public static T DederializerFromByte<T>(byte[] by)
        {


            //using作为语句，用于定义一个范围，在此范围的末尾将释放对象  
            //将字符串转化为内存流  
            MemoryStream ms = new MemoryStream(by, 1, by.Length - 1);

            T obj = default(T);
            try
            {
                obj = Serializer.Deserialize<T>(ms);
                ms.Close();
            }
            catch (Exception e)
            {
                ms.Close();
            }
            return obj;

        }
        //将文件数据转化为对象  
        public static T DederializerFromFile<T>(string filePath)
        {
            using (var file = File.OpenRead(filePath))
            {
                T obj = Serializer.Deserialize<T>(file);
                return obj;
            }
        }
    }


    /*
    [ProtoContract]
    public class SystemReHead
    {
        /// <summary>
        /// 结果
        /// </summary>
        [ProtoMember(1)]
        public int result;
        /// <summary>
        /// 错误信息
        /// </summary>
        [ProtoMember(2)]
        public string errorMsg;
    }


    */






    /// <summary>
    /// DES 加解密
    /// </summary>
    public static class DESTool
    {
        //默认密钥向量 
        private static byte[] Keys = { 0x12, 0x34, 0x56, 0x78, 0x90, 0xAB, 0xCD, 0xEF };
        /**/
        /**/
        /**/
        /// <summary> 
        /// DES加密字符串 
        /// </summary> 
        /// <param name="encryptString">待加密的字符串</param> 
        /// <param name="encryptKey">加密密钥,要求为8位</param> 
        /// <returns>加密成功返回加密后的字符串，失败返回源串</returns> 
        public static string EncryptDES(string encryptString, string encryptKey)
        {
            try
            {
                byte[] rgbKey = Encoding.UTF8.GetBytes(encryptKey.Substring(0, 8));
                byte[] rgbIV = Keys;
                byte[] inputByteArray = Encoding.UTF8.GetBytes(encryptString);
                DESCryptoServiceProvider dCSP = new DESCryptoServiceProvider();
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
        /// <param name="decryptKey">解密密钥,要求为8位,和加密密钥相同</param> 
        /// <returns>解密成功返回解密后的字符串，失败返源串</returns> 
        public static string DecryptDES(string decryptString, string decryptKey)
        {
            try
            {
                byte[] rgbKey = Encoding.UTF8.GetBytes(decryptKey);
                byte[] rgbIV = Keys;
                byte[] inputByteArray = Convert.FromBase64String(decryptString);
                DESCryptoServiceProvider DCSP = new DESCryptoServiceProvider();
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
    public class JinHuaCard
    {
        public static byte[] playCard = new byte[] {
            0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09, 0x0a, 0x0b, 0x0c, 0x0d,
            0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19, 0x1A, 0x1B, 0x1C, 0x1D,
            0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28, 0x29, 0x2a, 0x2b, 0x2c, 0x2d,
            0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37, 0x38, 0x39, 0x3a, 0x3b, 0x3c, 0x3d,
            0x41,0x42
        };
    }

    // 2 3
    public class MaJiangCard
    {
        private static bool initFlag = false;
        private static byte[] s_HuCardType = new byte[] {
          0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08, 0x09,//1~9 万
          0x11, 0x12, 0x13, 0x14, 0x15, 0x16, 0x17, 0x18, 0x19,//1~9 饼
          0x21, 0x22, 0x23, 0x24, 0x25, 0x26, 0x27, 0x28, 0x29,//1~9 条
          0x31, 0x32, 0x33, 0x34, 0x35, 0x36, 0x37                            //东南西北中发白（风字牌）
      };
    }
}
