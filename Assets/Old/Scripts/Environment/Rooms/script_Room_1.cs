using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_1 : MonoBehaviour {
    

    public GameObject Player;
    public GameObject Door;


    public float distanceWalked = 0;
    public float distanceNeeded = 30;
    Vector3 lastFramePos;

    void Start()
    {
        unlockRoom(false);
        lastFramePos = Player.transform.position;
    }

    void Update() {
        distanceWalked += Vector3.Distance(Player.transform.position, lastFramePos);
        lastFramePos = Player.transform.position;

        if (distanceWalked >= 5 && QuestLog.GetQuestEntryState("Room 1", 1) == QuestState.Active)
        {
            DialogueManager.StartConversation("Room 1");
            QuestLog.SetQuestEntryState("Room 1", 1, QuestState.Success);
            QuestLog.SetQuestEntryState("Room 1", 2, QuestState.Active);
        }
        if (distanceWalked >= 15 && QuestLog.GetQuestEntryState("Room 1", 2) == QuestState.Active)
        {
            DialogueManager.StartConversation("Room 1");
            QuestLog.SetQuestEntryState("Room 1", 2, QuestState.Success);
            QuestLog.SetQuestEntryState("Room 1", 3, QuestState.Active);
        }
        if (distanceWalked >= distanceNeeded && QuestLog.GetQuestEntryState("Room 1", 3) == QuestState.Active)
        {
            DialogueManager.StartConversation("Room 1");
            QuestLog.SetQuestEntryState("Room 1", 3, QuestState.Success);
            unlockRoom(true);
        }


        
    }


    void unlockRoom(bool b)
    {
        Door.GetComponent<script_WallDoor>().opened = b;
    }
}
