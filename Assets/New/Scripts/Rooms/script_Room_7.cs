
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_7 : MonoBehaviour {

    public GameObject Door;

	void Start () {
		
	}
	
	void Update () {
        if (QuestLog.GetQuestEntryState("Room 7", 1) == QuestState.Success
            && QuestLog.GetQuestEntryState("Room 7", 2) == QuestState.Success)
        {
            Door.GetComponent<script_WallDoor>().opened = true;
        }
	}

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            DialogueManager.StartConversation("Room 7");
        }
    }
}
