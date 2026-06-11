using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Sockets;
using System.Text;
using System.Threading;
using System.Threading.Tasks;

namespace dataUnit.SimpleUDP
{
    public class MyUdpClient
    {
        private volatile static MyUdpClient myUdpClient = null;
        private static object locker = new object();
        IPEndPoint rmtIpep = null;

        private ConcurrentQueue<ClinetReceivePacket> receiveDatas = new ConcurrentQueue<ClinetReceivePacket>();


        /// <summary>
        /// 网络状态  1 解析域名   2 login    4 relogin    6:同步    10 正常通信
        /// </summary>
        private byte netState = 0;


        public delegate void ReceiveData(ClinetReceivePacket packet);
        public event ReceiveData OnReceiveData;

        public delegate void ConnectServer();
        public event ConnectServer OnConnectServer;

        public delegate void DisConnectServer();
        public event DisConnectServer OnDisconnectServer;

        /// <summary>
        /// 以发送了数据包暂存
        /// </summary>
        private ConcurrentQueue<ClientSendPacket> send_caech = new ConcurrentQueue<ClientSendPacket>();
        ClientSendPacket clientSendPacketEntiey;

        ushort sendSn = 0;

        /// <summary>
        /// 网络延时 ms
        /// </summary>
        public int netDelay = 0;

        private DateTime lastSendDataTime = DateTime.Now;


        /// <summary>
        /// 最后收到数据的时间
        /// </summary>
        private DateTime lastReceiveDataTime = DateTime.Now;



        int clietKey = 0;
        public ushort sessionID = 0;
        private int clientPassword = 0;



        public int totle_receive_bytes = 0;
        public int totle_receive_packets = 0;

        public int totle_send_bytes = 0;
        public int totle_send_packets = 0;

        bool onLine = false;

        private readonly Socket socket;
        private readonly int _bufferSize = 64 * 1024;//64k
        byte[] receiveBuffer;
        SocketAsyncEventArgs sendArgs = new SocketAsyncEventArgs();
        SocketAsyncEventArgs receiveArgs = new SocketAsyncEventArgs();

        private ConcurrentQueue<ClinetReceivePacket> receivePackets = new ConcurrentQueue<ClinetReceivePacket>();


        private AutoResetEvent autoReceiveEvent = new AutoResetEvent(false);


        public static MyUdpClient Instance
        {
            get
            {
                if (myUdpClient == null)
                {
                    lock (locker)
                    {
                        // 如果类的实例不存在则创建，否则直接返回
                        if (myUdpClient == null)
                        {
                            myUdpClient = new MyUdpClient();
                        }
                    }
                }
                return myUdpClient;
            }
        }


        private MyUdpClient()
        {
            Random random = new Random();
            clietKey = random.Next(10000001, 99999999);

            IPEndPoint localIpep = new IPEndPoint(IPAddress.Any, 0);
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);
            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                const uint IOC_IN = 0x80000000;
                int IOC_VENDOR = 0x18000000;
                int SIO_UDP_CONNRESET = (int)(IOC_IN | IOC_VENDOR | 12);
                socket.IOControl((int)SIO_UDP_CONNRESET, new byte[] { Convert.ToByte(false) }, null);

            }
            socket.ReceiveBufferSize = 64 * 1024;
            receiveBuffer = new byte[_bufferSize];
            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, 0);

            socket.Bind(iPEndPoint);

            receiveArgs.SetBuffer(receiveBuffer, 0, receiveBuffer.Length);
            receiveArgs.RemoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
            receiveArgs.Completed += ReceiveCompleted;

            if (!socket.ReceiveFromAsync(receiveArgs))
            {
                // 同步完成时立即处理
                ReceiveCompleted(socket, receiveArgs);
            }


            Task.Run(NetManager);


        }

        private void ReceiveCompleted(object sender, SocketAsyncEventArgs args)
        {
            if (args.BytesTransferred >= ConstData.min_packet_len && args.SocketError == SocketError.Success)
            {

                byte[] bytes = new byte[args.BytesTransferred];
                Buffer.BlockCopy(args.Buffer, 0, bytes, 0, args.BytesTransferred);

                ClinetReceivePacket clinetReceivePacket = new ClinetReceivePacket(bytes);
                receivePackets.Enqueue(clinetReceivePacket);


                autoReceiveEvent.Set();

                //UDPReceive(bytes);


            }

            // 重新投递异步接收请求
            if (!((Socket)sender).ReceiveFromAsync(args))
            {
                ReceiveCompleted(sender, args);
            }
        }



        private void SendBytes(byte[] data)
        {


            sendArgs.SetBuffer(data, 0, data.Length);
            sendArgs.RemoteEndPoint = rmtIpep;
            socket.SendToAsync(sendArgs);
        }

        private void Send(ClientSendPacket clientSendPacket)
        {
            clientSendPacket.sessionID = sessionID;
            lastSendDataTime = DateTime.Now;
            clientSendPacket.sendTime = DateTime.Now;

            SendBytes(clientSendPacket.ToBytes());
        }


        private Task NetManager()
        {

            while (true)
            {
                try
                {

                    if (netState == 10)
                    {
                        CheckLostLine();
                        CheckAndReSend();
                        if (DateTime.Now.Subtract(lastSendDataTime).TotalSeconds > 5)
                        {
                            SendHeartPacket();
                        }

                    }
                    else
                    {
                        NetStepManager();
                    }
                    autoReceiveEvent.WaitOne(1000);

                    if (receivePackets.Count > 0)
                    {
                        UDPReceive();
                    }

                }
                catch (Exception ex)
                {
                    Console.WriteLine(ex.ToString());
                }
            }
        }

        private void CheckAndReSend()
        {
            if (netState == 10 && clientSendPacketEntiey != null)
            {
                if (DateTime.Now.Subtract(clientSendPacketEntiey.sendTime).TotalSeconds > 3)
                {

                    Send(clientSendPacketEntiey);
                }
            }
        }


        private void CheckLostLine()
        {
            if (onLine)
            {
                if (DateTime.Now.Subtract(lastReceiveDataTime).TotalMilliseconds > ConstData.client_lost_timeout)
                {
                    onLine = false;
                    netState = 1;
                    OnDisconnectServer();
                }
            }
        }

        private void NetStepManager()
        {
            if (netState == 0)
            {
                IPHostEntry iPHostEntry = Dns.GetHostEntry("fxsp.picp.net");
                rmtIpep = new IPEndPoint(iPHostEntry.AddressList[0], ConstData.ServerPort);
                //IPAddress ipAddress = IPAddress.Parse("192.168.0.255");
                //  rmtIpep = new IPEndPoint(IPAddress.Broadcast, NetConstData.ServerPort);
                //rmtIpep = new IPEndPoint(ipAddress, ConstData.ServerPort);
                netState = 2;
                NetStepManager();
            }
            else if (netState == 2)
            {//发送请求 key


                ClientLogin();
            }

        }


        public bool SendData(byte[] bytes, byte opcode)
        {
            bool result = false;
            if (netState == 10)
            {

                ClientSendPacket net = new ClientSendPacket(bytes);
                net.operateCode = opcode;

                if (clientSendPacketEntiey == null)
                {
                    clientSendPacketEntiey = net;


                    sendSn++;
                    clientSendPacketEntiey.sendSN = sendSn;


                    Send(clientSendPacketEntiey);
                    result = true;
                }
                else
                {
                    send_caech.Enqueue(net);
                    result = true;
                }

            }

            return result;
        }




        private void UDPReceive()
        {

            ClinetReceivePacket clinetReceivePacket;

            while (receivePackets.Count > 0)
            {
                try
                {
                    if (receivePackets.TryDequeue(out clinetReceivePacket))
                    {

                        lastReceiveDataTime = DateTime.Now;
                        totle_receive_bytes += clinetReceivePacket.len;
                        totle_receive_packets++;

                        switch (clinetReceivePacket.operateCode)
                        {
                            case (byte)OperateCode.responseLogin:
                                ReceiveResponseLogin(clinetReceivePacket);
                                break;
                            case (byte)OperateCode.askClientLoin:
                                netState = 2;
                                autoReceiveEvent.Set();
                                break;
                            case (byte)OperateCode.askClientReLoin:
                                AskClientReLoin();
                                break;
                            case (byte)OperateCode.responseDataPacket:
                                ResponseResponseReceiveData(clinetReceivePacket);
                                break;
                            case (byte)OperateCode.heart_packet:
                                ReceiveHeartPacket(clinetReceivePacket);
                                break;
                            default:
                                ReceiveDataPacket(clinetReceivePacket);
                                break;
                        }
                    }

                }
                catch (Exception e)
                {
                    Console.WriteLine(e.ToString());
                }
            }

        }

        private void AskClientReLoin()
        {

            string pwd = clientPassword.ToString();
            string result = DESHelper.EncryptDES(pwd, clietKey.ToString());

            byte[] data = Encoding.UTF8.GetBytes(result);
            ClientSendPacket netLayerPacket = new ClientSendPacket(data);
            netLayerPacket.operateCode = (byte)OperateCode.requestAskClientReLoin;

            byte[] bytes = netLayerPacket.ToBytes();
            Send(netLayerPacket);
        }


        ushort receiceSN = 65535;
        private void ReceiveDataPacket(ClinetReceivePacket packet)
        {
            if (packet.operateCode > 0x10)
            {
                if (receiceSN != packet.sendSN)
                {
                    receiceSN = packet.sendSN;

                    // if (OnReceiveData != null)
                    // {
                    //     OnReceiveData(packet);
                    // }
                    receiveDatas.Enqueue(packet);
                }
                ResponseReceiveData(packet);
            }
        }
        private void ReceiveHeartPacket(ClinetReceivePacket packet)
        {
            var x = DateTime.Now.Subtract(lastSendDataTime).TotalMilliseconds;
            netDelay = (int)x;
        }

        public ClinetReceivePacket GetData()
        {
            ClinetReceivePacket data = null;
            receiveDatas.TryDequeue(out data);
            return data;
        }
        private void ResponseResponseReceiveData(ClinetReceivePacket packet)
        {
            if (clientSendPacketEntiey != null && packet.sendSN == clientSendPacketEntiey.sendSN)
            {
                clientSendPacketEntiey = null;
                if (send_caech.Count > 0)
                {
                    while (clientSendPacketEntiey == null)
                    {
                        if (send_caech.TryDequeue(out clientSendPacketEntiey))
                        {
                            sendSn++;
                            clientSendPacketEntiey.sendSN = sendSn;
                            clientSendPacketEntiey.sendTime = DateTime.Now;

                            Send(clientSendPacketEntiey);
                        }
                    }
                }
            }

        }

        private void ResponseReceiveData(ClinetReceivePacket packet)
        {
            ClientSendPacket netLayerPacket = new ClientSendPacket(null);
            netLayerPacket.sendSN = packet.sendSN;
            netLayerPacket.operateCode = (byte)OperateCode.responseDataPacket;

            Send(netLayerPacket);
        }
        /// <summary>
        /// 发送心跳包
        /// </summary>
        /// <param name="flag">1  代表需要回复的心跳包,0,不用回复</param>
        private void SendHeartPacket()
        {
            byte[] byteArray = BitConverter.GetBytes(netDelay);

            ClientSendPacket netLayerPacket = new ClientSendPacket(byteArray);
            netLayerPacket.operateCode = (byte)OperateCode.heart_packet;


            Send(netLayerPacket);
        }
        private void ClientLogin()
        {

            string skey = clietKey.ToString();
            string result = DESHelper.EncryptDES(skey);
            byte[] data = Encoding.UTF8.GetBytes(result);
            ClientSendPacket netLayerPacket = new ClientSendPacket(data);
            netLayerPacket.operateCode = (byte)OperateCode.login;

            Send(netLayerPacket);
        }

        /// <summary>
        /// 收到登录请求
        /// </summary>
        /// <param name="packet"></param>
        private void ReceiveResponseLogin(ClinetReceivePacket packet)
        {
            string info = Encoding.UTF8.GetString(packet.payload.ToArray());
            string des = DESHelper.DecryptDES(info, clietKey.ToString());
            if (des != info)
            {

                clientPassword = Convert.ToInt32(des);
                sessionID = packet.sessionID;
                netState = 10;

            }
        }
    }


    /// <summary>
    /// 客户端收到的数据包结构
    /// </summary>
    public class ClinetReceivePacket : NetLayerPacket
    {
        public ClinetReceivePacket(byte[] sbytes, bool sendData = true) : base(sbytes, false)
        {
        }

        public DateTime receiveTime = DateTime.Now;
    }

    internal class ClientSendPacket : NetLayerPacket
    {
        public ClientSendPacket(byte[] sbytes) : base(sbytes, true)
        { }
        public DateTime sendTime = DateTime.Now;

    }

    internal interface IClientEventListener
    {
        /// <summary>
        /// New remote peer connected to host, or client connected to remote host
        /// </summary>
        /// <param name="peer">Connected peer object</param>
        void OnServerConnected();

        /// <summary>
        /// Peer disconnected
        /// </summary>
        /// <param name="peer">disconnected peer</param>
        /// <param name="disconnectInfo">additional info about reason, errorCode or data received with disconnect message</param>
        void OnServerDisconnected();



        /// <summary>
        /// Received some data
        /// </summary>
        /// <param name="peer">From peer</param>
        /// <param name="reader">DataReader containing all received data</param>
        /// <param name="channelNumber">Number of channel at which packet arrived</param>
        /// <param name="deliveryMethod">Type of received packet</param>
        void OnNetworkReceive(ClinetReceivePacket clinetReceivePacket);

    }
}
