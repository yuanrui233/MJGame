using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class RoomGetName : MonoBehaviour
{
    public Text name;

    private void Start()
    {
        name = GetComponent<Text>();
        name.text = PB.userInfo.userDataEntity.account;
    }
}
