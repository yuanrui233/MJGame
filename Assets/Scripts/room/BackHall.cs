using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

public class BackHall : MonoBehaviour
{
    public void leaveRoomButton()
    {
        
        SceneManager.LoadScene("MainScence");
    }
}
