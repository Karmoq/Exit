using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_8 : MonoBehaviour {

    public GameObject Door;

	void Start () {
		
	}
	
	void Update () {
		if(QuestLog.GetQuestEntryState("Room 8", 1) == QuestState.Success)
        {
            Door.GetComponent<script_WallDoor>().opened = true;
        }
	}

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            //DialogueManager.StartConversation("Irene Conversation");
        }
    }
}
