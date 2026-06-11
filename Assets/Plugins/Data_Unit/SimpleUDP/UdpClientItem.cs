using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace dataUnit.SimpleUDP
{
    public class UdpClientItem
    {

        public ulong ipPort = 0;

        /// <summary>
        /// 对端IP地址信息
        /// </summary>
        public IPEndPoint rmtIpep = null;
        public ushort sessionID = 0;

        public uint clietKey = 0;
        /// <summary>
        ///接收到的 随机密码
        /// </summary>
        public uint clientPassword = 0;


        public ushort sendSn = 0;


        public UdpServer udpServer;

        /// <summary>
        /// 网络延时 ms
        /// </summary>
        public int netDelay = 0;

        private SeverNetLayerSendPacket netNetLayerSendPacket;

        public delegate void ReceiveDataPacket(UdpClientItem udpClientItem, ServerNetReceivePacket receivePacket);
        public event ReceiveDataPacket OnReceiveDataPacket;




        /// <summary>
        /// 最后一次接收时间,用于判断是不是掉线
        /// </summary>
        public DateTime last_receive_data_time = DateTime.Now;
        public DateTime last_send_data_time = DateTime.Now;

        private ConcurrentQueue<SeverNetLayerSendPacket> sendCaech = new ConcurrentQueue<SeverNetLayerSendPacket>();




        public uint totleReceiveBytes = 0;
        public uint totleReceivePackets = 0;
        public uint totleSend = 0;


        public UdpClientItem(ushort _sessionID, IPEndPoint iPEndPoint, uint _clietKey, UdpServer us)
        {
            sessionID = _sessionID;
            rmtIpep = iPEndPoint;
            udpServer = us;
            clietKey = _clietKey;

            ipPort = ConstData.IPEndPointToUlong(iPEndPoint);

            Random random = new Random();
            clientPassword = (uint)random.Next(1000000000, 2100000000);

            //    ResponseSID();

        }


        public void ReceiveData(ServerNetReceivePacket packet)
        {

            last_receive_data_time = DateTime.Now;
            totleReceiveBytes += packet.len;
            totleReceivePackets++;

            switch (packet.operateCode)
            {
                case (byte)OperateCode.heart_packet:
                    ResponseHeartPacket(packet);
                    break;
                case (byte)OperateCode.responseDataPacket:
                    OnReceiveConifmPacket(packet);
                    break;
                default:
                    //if(OnReceiveDataPacket!=null)
                    //    OnReceiveDataPacket(this, packet);

                    OnReceiveData(packet);


                    break;
            }




        }



        private void ResponseHeartPacket(ServerNetReceivePacket packet)
        {
            byte[] bytes = packet.payload.ToArray();
            netDelay = BitConverter.ToInt32(packet.payload.ToArray(), 0);

            Send(packet.ToBytes());
        }



        /// <summary>
        /// UDP 发送数据
        /// </summary>
        /// <param name="data">待发送的数据</param>
        private void Send(byte[] data)
        {
            Send(data, this.rmtIpep);
        }

        private void Send(byte[] data, IPEndPoint iPEndPoint)
        {
            udpServer.Send(data, iPEndPoint);
        }


        public void ResponseSID()
        {

            string info = clientPassword.ToString();
            string key = clietKey.ToString();
            string kinfo = DESHelper.EncryptDES(info, key);

            NetLayerPacket packet = new NetLayerPacket(Encoding.UTF8.GetBytes(kinfo));
            packet.sessionID = sessionID;
            packet.operateCode = (byte)OperateCode.responseLogin;


            Send(packet.ToBytes());



        }

        public bool SendPacket(byte[] bytes, byte opcode)
        {
            SeverNetLayerSendPacket netNetLayerSendPacket = new SeverNetLayerSendPacket(bytes);
            netNetLayerSendPacket.operateCode = opcode;

            return SendPacket(netNetLayerSendPacket);

        }
        private bool SendPacket(SeverNetLayerSendPacket packet)
        {
            if (packet.operateCode < (byte)OperateCode.responseDataPacket)
            {
                return false;
            }

            packet.sessionID = sessionID;
            if (netNetLayerSendPacket == null)
            {
                netNetLayerSendPacket = packet;

                sendSn++;
                netNetLayerSendPacket.sendSN = sendSn;
                netNetLayerSendPacket.sendTime = DateTime.Now;

                Send(packet.ToBytes());

            }
            else
            {

                if (sendCaech.Count < 1000)
                {
                    sendCaech.Enqueue(packet);
                }
            }
            return false;
        }

        ushort receiveSn = 65535;
        private void OnReceiveData(ServerNetReceivePacket packet)
        {
            NetLayerPacket netNetLayerPacket = new NetLayerPacket(null);
            netNetLayerPacket.operateCode = (byte)OperateCode.responseDataPacket;
            netNetLayerPacket.sessionID = sessionID;
            netNetLayerPacket.sendSN = packet.sendSN;

            Send(netNetLayerPacket.ToBytes());
            if (packet.sendSN != receiveSn)
            {
                receiveSn = packet.sendSN;
                udpServer.OnClientReceive(this, packet);
            }
        }

        private void OnReceiveConifmPacket(ServerNetReceivePacket packet)
        {
            if (packet.sendSN == sendSn)
            {
                //清空发送
                netNetLayerSendPacket = null;

                if (sendCaech.Count > 0)
                {
                    if (sendCaech.TryDequeue(out netNetLayerSendPacket))
                    {
                        sendSn++;
                        netNetLayerSendPacket.sendSN = sendSn;
                        netNetLayerSendPacket.sendTime = DateTime.Now;
                        Send(packet.ToBytes());
                    }
                }

            }

        }
        public void CheckAndReSend()
        {
            //清空发送
            if (netNetLayerSendPacket != null)
            {
                if (DateTime.Now.Subtract(netNetLayerSendPacket.sendTime).TotalSeconds > 3)
                {
                    Send(netNetLayerSendPacket.ToBytes());
                }
            }
        }
        public bool CheckOnDisConnected()
        {

            if (DateTime.Now.Subtract(last_receive_data_time).TotalMilliseconds > ConstData.client_lost_timeout)
            {
                return true;
            }
            return false;
        }
    }
}
