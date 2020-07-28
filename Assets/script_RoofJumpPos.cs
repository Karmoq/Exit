using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_RoofJumpPos : MonoBehaviour {

    public GameObject InterlogControl;

    
    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            InterlogControl.GetComponent<script_Room_Interlog_2>().jump();
        }
    }
}
