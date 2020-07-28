using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
public class script_Room_4 : MonoBehaviour {

    public GameObject Irene;
    public GameObject Door;


	void Start () {
		
	}
	
	void Update () {
		if(QuestLog.GetQuestEntryState("Room 4", 2) == QuestState.Success) Door.GetComponent<script_WallDoor>().opened = true;
	}

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if (QuestLog.GetQuestEntryState("Room 4", 1) == QuestState.Active)
            {
                //Irene.GetComponent<script_Irene>().following = FollowState.Normal;
                QuestLog.SetQuestEntryState("Room 4", 2, QuestState.Active);
                DialogueManager.StartConversation("Room 4");
            }
        }
    }
}
