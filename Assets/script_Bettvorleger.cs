using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Bettvorleger : MonoBehaviour {

    public GameObject RoomControl;

	void Start () {
		
	}
	
	void Update () {
		
	}

    private void OnTriggerStay(Collider other)
    {
        Debug.Log(other.tag);
        if (other.tag == "Jean")
        {
            RoomControl.GetComponent<script_Room_Bedroom>().JeanArrivedAtBed();
        }
        if(other.tag == "Irene")
        {
            RoomControl.GetComponent<script_Room_Bedroom>().IreneArrivedAtBed();
        }
    }
}
