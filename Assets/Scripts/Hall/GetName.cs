using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class GetName : MonoBehaviour
{
    public Text name;

    private void Start()
    {
        name = GetComponent<Text>();
        name.text = PB.userInfo.userDataEntity.account;
    }
}
