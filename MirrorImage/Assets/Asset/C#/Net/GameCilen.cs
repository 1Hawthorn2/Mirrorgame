using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Net.Sockets;
using System.Net;
using System;
using GameServer;


public class GameCilen : MonoBehaviour
{
    public static GameCilen instance;
    public static int dataBufferSize = 4096;

    public string ip = "127.0.0.1";
    public int port = 29650;
    public int myId = 0;
    public TCP tcp;

    private delegate void PacketHandler(Packet _packet);
    private static Dictionary<int, PacketHandler> packetHandlers;
    
    private void Awake()
    {
        if (instance == null)
        {
            instance = this;
        }
        else if (instance != this)
        {
            Debug.Log("Instance already exists, destroying object!");
            Destroy(this);
        }
    }

    private void Start()
    {
        tcp = new TCP();
    }
    public void ConnectToserver()
    {
        InitializeClientDate();
        tcp.Connect();
        Debug.Log("尝试链接");
    }
    public class TCP
    {
        public TcpClient socket;
        private NetworkStream stream;
        private byte[] receiveBuffer;
        private Packet receiveData;
        public void Connect()
        {
            socket = new TcpClient
            {
                ReceiveBufferSize = dataBufferSize,
                SendBufferSize = dataBufferSize
            };
            receiveBuffer = new byte[dataBufferSize];

            try
            {
                socket.BeginConnect(instance.ip, instance.port, ConnectCallback, socket);
            }
            catch (Exception ex)
            {
                Debug.LogError($"连接启动失败: {ex.Message}");
            }
        }
        private void ConnectCallback(IAsyncResult _result)
        {
            try
            {
                socket.EndConnect(_result);

                if (!socket.Connected)
                {
                    Debug.LogError("连接失败：无法连接到服务器");
                    return;
                }

                Debug.Log("成功连接到服务器！");

                stream = socket.GetStream();

                receiveData= new Packet();

                stream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
            }
            catch (Exception ex)
            {
                Debug.LogError($"连接回调错误: {ex.Message}");
            }

        }
        public void SendData(Packet _packet)
        {
            try
            {
                if (socket != null)
                {
                    stream.BeginWrite(_packet.ToArray(),0,_packet.Length(),null,null);
                }
            }
            catch (Exception ex)
            {
                Debug.Log($"TCP发送数据错误: {ex.Message}");
            }
        }
        private void ReceiveCallback(IAsyncResult _result)
        {
            try
            {
                int _byteLength = stream.EndRead(_result);
                if (_byteLength <= 0)
                {
                    Debug.Log("服务器断开连接");
                    return;
                }

                byte[] _data = new byte[_byteLength];
                Array.Copy(receiveBuffer, _data, _byteLength);
                Debug.Log($"收到服务器数据，长度: {_byteLength}");

                // 继续监听数据
                receiveData.Reset(HandleData(_data));
                stream.BeginRead(receiveBuffer, 0, dataBufferSize, ReceiveCallback, null);
            }
            catch (Exception _ex)
            {
                Debug.LogError($"TCP接收数据错误: {_ex}");
            }
        }
        private bool HandleData(byte[] _data)
        {
            int _packetLength = 0;

            receiveData.SetBytes(_data);
            if (receiveData.UnreadLength() >= 4)
            {
                _packetLength= receiveData.ReadInt();
                if (_packetLength <= 0)
                {
                    return true;
                }
            }
            while (_packetLength > 0 && _packetLength <= receiveData.UnreadLength())
            {
                byte[] _packetBytes = receiveData.ReadBytes(_packetLength);
                ThreadManager.ExecuteOnMainThread(() =>
                {
                    using Packet _packet = new Packet(_packetBytes); // 使用using声明而不是using语句块
                    int _packetId = _packet.ReadInt();
                    packetHandlers[_packetId](_packet);
                });
                _packetLength = 0;
                 if (receiveData.UnreadLength() >= 4)
                {
                    _packetLength = receiveData.ReadInt();
                    if (_packetLength <= 0)
                    {
                        return true;
                    }
                }
            }
            if(_packetLength <= 1)
            {
                return true;
            }
            return false;
            
        }
    }
    private void InitializeClientDate()
    {
        packetHandlers = new Dictionary<int, PacketHandler>()
        {
            {(int)ServerPackets.welcome,ClienHandle.Welcome}
            
        };
        Debug.Log("初始化客户端数据");
    }
}
