using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_HopScotch : MonoBehaviour {

    public GameObject Door;
    public GameObject Irene;
    public int lastNumber;
    public int failedAttempts = 0;

	void Start () {
        lastNumber = 0;
	}
	
	void Update () {
        //if (QuestLog.GetQuestEntryState("Room 5", 3) == QuestState.Active)
        {
            //Irene.GetComponent<script_Irene>().following = FollowState.Hopscotch;
        }
    }

    public void catchNumber(int i)
    {
        
        if (i == lastNumber + 1)
        {
            if (i == 9)
            {
                Door.GetComponent<script_WallDoor>().opened = true;
                //Irene.GetComponent<script_Irene>().following = FollowState.Normal;
                QuestLog.SetQuestEntryState("Room 5", 2, QuestState.Success);
                QuestLog.SetQuestEntryState("Room 5", 3, QuestState.Success);
                QuestLog.SetQuestEntryState("Room 5", 4, QuestState.Success);
                DialogueManager.StartConversation("Room 5");
                Debug.Log(QuestLog.GetQuestEntryState("Room 5", 4));
            }
            lastNumber = i;
        } else {
            lastNumber = 0;
            failedAttempts += 1;
        }
    }
}
