using GameServer;
using System.Collections;
using System.Collections.Generic;
using UnityEditor.PackageManager;
using UnityEngine;

public class ClienHandle : MonoBehaviour
{
    //必须要跟服务器的welcome顺序一样
    public static void Welcome(Packet _packet)
    {
        string _msg = _packet.ReadString();
        int _myId = _packet.ReadInt();

        Debug.Log($"Message from server: {_msg}");
        GameCilen.instance.myId = _myId;
        ClientSend.WelcomeReceived();
    }
}
