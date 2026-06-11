using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace dataUnit.SimpleUDP
{

    public class SeverNetLayerSendPacket : NetLayerPacket
    {
        public SeverNetLayerSendPacket(byte[] data) : base(data) { }

        public DateTime sendTime;
    }



    /// <summary>
    /// 网络层收到的数据包结构
    /// </summary>
    public class ServerNetReceivePacket : NetLayerPacket
    {
        public ServerNetReceivePacket(byte[] sbytes) : base(sbytes, false)
        {

        }
        /// <summary>
        /// 对端的IP信息
        /// </summary>
        public IPEndPoint rmtIpep;
    }

    /// <summary>
    /// 网络层操控协议包
    /// </summary>
    public class NetLayerPacket
    {
        /// <summary>
        /// 数据包长度
        /// </summary>
        public ushort len
        {
            get
            {
                return (ushort)datas.Length;
            }
            set
            {
                MemoryMarshal.Write(datas.AsSpan().Slice(0, 2), ref value);
            }
        }
        /// <summary>
        /// 会话ID 第5个字节,取2个
        /// </summary>
        public ushort sessionID
        {
            get
            {

                return MemoryMarshal.Read<ushort>(datas.AsSpan().Slice(2, 2));
            }
            set
            {
                MemoryMarshal.Write(datas.AsSpan().Slice(2, 2), ref value);
            }
        }

        /// <summary>
        /// 01请求sid  02 返回id 和pwd 可以开始通信     0xa0 数据包
        /// </summary>     
        public byte operateCode
        {

            get
            {
                return datas[4];
            }
            set
            {
                datas[4] = value;
            }
        }

        /// <summary>
        /// Send Number 
        /// </summary>
        public ushort sendSN
        {
            get
            {

                return MemoryMarshal.Read<ushort>(datas.AsSpan().Slice(5, 2));
            }
            set
            {
                MemoryMarshal.Write(datas.AsSpan().Slice(5, 2), ref value);
            }
        }

        public Span<byte> payload
        {
            get
            {

                return datas.AsSpan().Slice(7, datas.Length - 8);
            }
        }

        private byte[] datas = null;

        public NetLayerPacket(byte[] sbytes, bool sendData = true)
        {
            if (sendData)
            {

                int slen = 8;
                if (sbytes != null)
                {

                    slen += sbytes.Length;
                }

                datas = new byte[slen];
                len = (ushort)datas.Length;


                if (sbytes != null)
                {

                    Buffer.BlockCopy(sbytes, 0, datas, 7, sbytes.Length);
                }

            }
            else
            {
                this.datas = sbytes;
            }
        }



        public byte[] ToBytes()
        {
            ushort end = (ushort)(len - 1);
            datas[end] = 0;
            for (int i = 0; i < end; i++)
            {
                datas[end] += datas[i];
            }

            return datas;
        }

    }
}
