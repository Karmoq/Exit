using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_2 : MonoBehaviour {

    public GameObject Player;


    public float distanceWalked = 0;
    public Vector3 lastPos;
    float reminderCounter = 80;
	void Start () {
        lastPos = Player.transform.position;
	}
	

	void Update () {
        
        


        if (distanceWalked >= 15 && QuestLog.GetQuestEntryState("Room 2", 2) == QuestState.Active)
        {
            DialogueManager.StartConversation("Room 2");
            QuestLog.SetQuestEntryState("Room 2", 2, QuestState.Success);
            QuestLog.SetQuestEntryState("Room 2", 3, QuestState.Active);
        }
        if(distanceWalked >= 30 && QuestLog.GetQuestEntryState("Room 2", 3) == QuestState.Active)
        {
            DialogueManager.StartConversation("Room 2");
            QuestLog.SetQuestEntryState("Room 2", 3, QuestState.Success);
            QuestLog.SetQuestEntryState("Room 2", 4, QuestState.Active);
        }

        if (distanceWalked >= reminderCounter
            && QuestLog.GetQuestEntryState("Room 2", 4) == QuestState.Active 
            && QuestLog.GetQuestEntryState("Room 2", 5) != QuestState.Success)
        {
            DialogueManager.StartConversation("Room 2");
            reminderCounter += 50;
        }



    }

    private void OnTriggerStay(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            distanceWalked += Vector3.Distance(lastPos, Player.transform.position);
            lastPos = Player.transform.position;
        }
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.gameObject.tag == "Player")
        {
            if(QuestLog.GetQuestEntryState("Room 2", 1) == QuestState.Active)
            {
                DialogueManager.StartConversation("Room 2");
                QuestLog.SetQuestEntryState("Room 2", 1, QuestState.Success);
                QuestLog.SetQuestEntryState("Room 2", 2, QuestState.Active);
            }
        }
    }
}
