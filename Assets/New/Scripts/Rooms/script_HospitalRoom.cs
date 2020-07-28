using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_HospitalRoom : MonoBehaviour {
    public GameObject Door;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Door.GetComponent<script_WallDoor>().setDoor(true);
        }
    }
}
