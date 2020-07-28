using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_6 : MonoBehaviour {

    public GameObject Object1;
    public GameObject Object2;
    public GameObject Object3;
    public bool obj1 = false;
    public bool obj2 = false;
    public bool obj3 = false;

    public GameObject Player;
    public GameObject Door;

    void Start () {
		
	}
	
	void Update () {
        Transform aimedObject = Player.GetComponent<script_Player_Interaction>().aimedObject;
        if(aimedObject != null)
        {
            if (aimedObject.gameObject == Object1) obj1 = true;
            if (aimedObject.gameObject == Object2) obj2 = true;
            if (aimedObject.gameObject == Object3) obj3 = true;
        }
        if(obj1 && obj2 && obj3 && QuestLog.GetQuestEntryState("Room 6", 2) == QuestState.Success)
        {
            Door.GetComponent<script_WallDoor>().opened = true;
        }
	}

    private void OnTriggerStay(Collider other)
    {
        if (other.tag == "Player")
        {
            if (QuestLog.GetQuestEntryState("Room 6", 1) == QuestState.Active)
            {
                if (!DialogueManager.IsConversationActive)
                {
                    DialogueManager.StartConversation("Room 6");
                    QuestLog.SetQuestEntryState("Room 6", 1, QuestState.Success);
                    QuestLog.SetQuestEntryState("Room 6", 2, QuestState.Active);
                }
            }
        }
    }
}
