using System;
using System.Collections;
using System.Collections.Generic;
using DataUnit;
using UnityEngine;
using UnityEngine.UI;

public class GetRoomInformation : MonoBehaviour
{
    public Text roomID;
    
    private void Start()
    {
        //Debug.Log(PB.roomCJ.roomDataEntity.roomID.ToString());
        //获取信息
        roomID.text = PB.roomCJ.roomDataEntity.roomID.ToString();
        
    }
}
