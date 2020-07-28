using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_ParkingLot : MonoBehaviour {

    public GameObject RoofControl;

	void Start () {
		
	}
	
	void Update () {
		
	}

    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            RoofControl.GetComponent<script_Room_Interlog_2>().resetPlayer();
            QuestLog.SetQuestEntryState("Interlog 2", 2, QuestState.Success);
        }
    }
}
