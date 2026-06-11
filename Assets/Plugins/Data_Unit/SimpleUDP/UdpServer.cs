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
    public class UdpServer
    {
        private volatile static UdpServer udpServer = null;
        private static object locker = new object();

        private readonly Socket socket;
        private readonly int _bufferSize = 64 * 1024;//64k
        byte[] receiveBuffer;
        SocketAsyncEventArgs sendArgs = new SocketAsyncEventArgs();
        SocketAsyncEventArgs receiveArgs = new SocketAsyncEventArgs();

        private ushort _sessionNumberStart = 10000;

        private Dictionary<ushort, UdpClientItem> dic_sessionIDList = new Dictionary<ushort, UdpClientItem>();

        private ConcurrentQueue<ReceivePacket> receivePackets = new ConcurrentQueue<ReceivePacket>();


        public delegate void OnClientDisconnect(UdpClientItem udpClient);
        public delegate void OnClientConnected(UdpClientItem udpClient);
        public delegate void OnClientReceiveData(UdpClientItem udpClientItem, ServerNetReceivePacket serverNetReceivePacket);

        public event OnClientDisconnect onClientDisconnect;
        public event OnClientConnected onClientConnected;
        public event OnClientReceiveData onClientReceiveData;


        public void Test()
        {
            byte[] data = new byte[1000];

            foreach (var x in dic_sessionIDList.Values)
            {
                x.SendPacket(data, 77);
            }
        }

        //   private AutoResetEvent autoEvent_receive_thread = new AutoResetEvent(false);
        private AutoResetEvent autoReceiveEvent = new AutoResetEvent(false);
        private ushort sessionNumberStart
        {
            get
            {
                _sessionNumberStart++;
                while (dic_sessionIDList.ContainsKey(_sessionNumberStart))
                {
                    _sessionNumberStart++;

                    if (_sessionNumberStart > 65000)
                    {
                        _sessionNumberStart = 10000;
                    }


                }
                return _sessionNumberStart;
            }
        }

        public static UdpServer Instance
        {
            get
            {
                if (udpServer == null)
                {
                    lock (locker)
                    {
                        // 如果类的实例不存在则创建，否则直接返回
                        if (udpServer == null)
                        {
                            udpServer = new UdpServer();
                        }
                    }
                }
                return udpServer;
            }
        }
        private UdpServer()
        {
            socket = new Socket(AddressFamily.InterNetwork, SocketType.Dgram, ProtocolType.Udp);


            if (Environment.OSVersion.Platform == PlatformID.Win32NT)
            {
                const uint IOC_IN = 0x80000000;
                int IOC_VENDOR = 0x18000000;
                int SIO_UDP_CONNRESET = (int)(IOC_IN | IOC_VENDOR | 12);
                socket.IOControl((int)SIO_UDP_CONNRESET, new byte[] { Convert.ToByte(false) }, null);

            }
            socket.ReceiveBufferSize = 10 * 1024 * 1024;
            socket.SendBufferSize = 2 * 1024 * 1024;

            receiveBuffer = new byte[_bufferSize];

            IPEndPoint iPEndPoint = new IPEndPoint(IPAddress.Any, ConstData.ServerPort);

            socket.Bind(iPEndPoint);



            receiveArgs.SetBuffer(receiveBuffer, 0, receiveBuffer.Length);
            receiveArgs.RemoteEndPoint = new IPEndPoint(IPAddress.Any, 0);
            receiveArgs.Completed += ReceiveCompleted;

            if (!socket.ReceiveFromAsync(receiveArgs))
            {
                // 同步完成时立即处理
                ReceiveCompleted(socket, receiveArgs);
            }



            Task.Run(NetManageThread);


        }

        private void ReceiveCompleted(object sender, SocketAsyncEventArgs args)
        {
            if (args.BytesTransferred >= ConstData.min_packet_len && args.SocketError == SocketError.Success)
            {
                // ProcessData(args.Buffer, args.BytesTransferred, (IPEndPoint)args.RemoteEndPoint);

                ReceivePacket receivePacket = new ReceivePacket();
                byte[] bytes = new byte[args.BytesTransferred];

                Buffer.BlockCopy(args.Buffer, 0, bytes, 0, args.BytesTransferred);
                receivePacket.Data = bytes;
                receivePacket.remoteEndPoint = (IPEndPoint)args.RemoteEndPoint;

                receivePackets.Enqueue(receivePacket);

                autoReceiveEvent.Set();
            }

            // 重新投递异步接收请求
            if (!((Socket)sender).ReceiveFromAsync(args))
            {
                ReceiveCompleted(sender, args);
            }
        }


        public bool SendDataByUdpItem(ushort ssid, byte[] bytes, byte opid=0x20)
        {
            if (dic_sessionIDList.ContainsKey(ssid))
            {
                return dic_sessionIDList[ssid].SendPacket(bytes, opid);
            }
            return false;
        }

        private void ProcessData()
        {
            ReceivePacket packet;

            while (receivePackets.Count > 0)
            {
                try
                {
                    if (receivePackets.TryDequeue(out packet))
                    {
                        if (ConstData.CheckCheckSum(packet.Data))
                        {
                            ServerNetReceivePacket serverNetReceivePacket = new ServerNetReceivePacket(packet.Data);
                            serverNetReceivePacket.rmtIpep = packet.remoteEndPoint;

                            if (serverNetReceivePacket.operateCode >= (byte)OperateCode.heart_packet)
                            {
                                if (dic_sessionIDList.ContainsKey(serverNetReceivePacket.sessionID))
                                {
                                    ulong ipPort = ConstData.IPEndPointToUlong(serverNetReceivePacket.rmtIpep);
                                    var x = dic_sessionIDList[serverNetReceivePacket.sessionID];
                                    if (x.ipPort == ipPort)
                                    {
                                        dic_sessionIDList[serverNetReceivePacket.sessionID].ReceiveData(serverNetReceivePacket);
                                    }
                                    else
                                    {
                                        //IP 或者是端口不对.发送要求重新认证
                                        AskReLogin(serverNetReceivePacket);
                                    }
                                }
                                else
                                {
                                    AskLogin(serverNetReceivePacket);
                                }

                            }
                            else
                            {
                                if (serverNetReceivePacket.operateCode == (byte)OperateCode.login)
                                {
                                    ClientLogin(serverNetReceivePacket);
                                }
                                if (serverNetReceivePacket.operateCode == (byte)OperateCode.requestAskClientReLoin)
                                {
                                    ClientReLogin(serverNetReceivePacket);
                                }

                            }
                        }
                        Console.WriteLine($"{packet.remoteEndPoint}++{packet.Data[4]}");

                    }
                }
                catch (Exception ex) { Console.WriteLine(ex.ToString()); }
            }






        }

        public void Send(byte[] data, IPEndPoint endpoint)
        {
            sendArgs.SetBuffer(data, 0, data.Length);
            sendArgs.RemoteEndPoint = endpoint;
            socket.SendToAsync(sendArgs);
        }

        private void AskReLogin(ServerNetReceivePacket spacket)
        {
            NetLayerPacket packet = new NetLayerPacket(null);
            packet.sessionID = spacket.sessionID;
            packet.operateCode = (byte)OperateCode.askClientReLoin;
            byte[] temp = packet.ToBytes();
            Send(temp, spacket.rmtIpep);
        }
        /// <summary>
        /// 服务端没有客户端信息,要求重新走登录过程
        /// </summary>
        /// <param name="spacket"></param>
        private void AskLogin(ServerNetReceivePacket spacket)
        {
            NetLayerPacket packet = new NetLayerPacket(null);
            packet.sessionID = spacket.sessionID;
            packet.operateCode = (byte)OperateCode.askClientLoin;
            byte[] temp = packet.ToBytes();
            Send(temp, spacket.rmtIpep);
        }

        private void ClientLogin(ServerNetReceivePacket spacket)
        {
            if (dic_sessionIDList.Count < 50000)
            {
                string getkey = Encoding.UTF8.GetString(spacket.payload.ToArray());
                string number = DESHelper.DecryptDES(getkey);

                if (getkey != number)
                {
                    UdpClientItem udpClientItem = null;
                    uint clientKey = Convert.ToUInt32(number);
                    ulong ipPort = ConstData.IPEndPointToUlong(spacket.rmtIpep);
                    foreach (var x in dic_sessionIDList.Values)
                    {
                        if (ipPort == x.ipPort)
                        {
                            if (x.clietKey == clientKey)
                            {
                                udpClientItem = x;
                            }
                            else
                            {
                                if (onClientDisconnect != null)
                                    onClientDisconnect(x);

                                dic_sessionIDList.Remove(x.sessionID);
                            }
                            break;
                        }
                    }

                    if (udpClientItem == null)
                    {
                        udpClientItem = new UdpClientItem(sessionNumberStart, spacket.rmtIpep, clientKey, this);
                        dic_sessionIDList.Add(udpClientItem.sessionID, udpClientItem);

                        if (onClientConnected != null)
                            onClientConnected(udpClientItem);
                    }
                    udpClientItem.ResponseSID();

                }
            }
        }

        private void ClientReLogin(ServerNetReceivePacket spacket)
        {
            if (dic_sessionIDList.ContainsKey(spacket.sessionID))
            {
                UdpClientItem item = dic_sessionIDList[spacket.sessionID];
                string strInfo = Encoding.UTF8.GetString(spacket.payload.ToArray());

                string desstr = DESHelper.DecryptDES(strInfo, item.clientPassword.ToString());
                if (desstr != strInfo)
                {

                    uint ui = uint.Parse(desstr);
                    if (ui == item.clietKey)
                    {
                        //更新IP信息
                        item.rmtIpep = spacket.rmtIpep;
                        item.ipPort = ConstData.IPEndPointToUlong(spacket.rmtIpep);

                    }
                    else
                    {
                        AskLogin(spacket);
                    }

                }

            }
        }



        public void OnClientReceive(UdpClientItem udpClientItem, ServerNetReceivePacket packet)
        {
            if (onClientReceiveData != null)
            { onClientReceiveData(udpClientItem, packet); }
        }


        private void NetManager()
        {

            List<UdpClientItem> list = new List<UdpClientItem>();

            try
            {

                foreach (var x in dic_sessionIDList.Values)
                {
                    if (x.CheckOnDisConnected())
                    {
                        list.Add(x);
                    }
                }
                foreach (var x in list)
                {
                    if (onClientDisconnect != null)
                    {
                        onClientDisconnect(x);

                    }
                    dic_sessionIDList.Remove(x.sessionID);
                }


                foreach (var x in dic_sessionIDList.Values)
                {
                    x.CheckAndReSend();
                }
            }
            catch
            { }


        }

        private void NetManageThread()
        {
            while (true)
            {
                NetManager();

                autoReceiveEvent.WaitOne(1000);
                ProcessData();
            }
        }
    }
}
