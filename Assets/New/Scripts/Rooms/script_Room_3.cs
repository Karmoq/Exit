using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
public class script_Room_3 : MonoBehaviour {

    public GameObject Player;
    public GameObject Door;

    public GameObject Bed1;
    public GameObject Bed2;
    public GameObject Bed3;
    public GameObject Bed4;
    public bool bed1 = false;
    public bool bed2 = false;
    public bool bed3 = false;
    public bool bed4 = false;

    void Start () {
		
	}
	
	void Update () {
        GameObject aimedObj;
        if (Player.GetComponent<script_Player_Interaction>().aimedObject != null)
        {
            aimedObj = Player.GetComponent<script_Player_Interaction>().aimedObject.gameObject;

            if (aimedObj == Bed1) bed1 = true;
            if (aimedObj == Bed2) bed2 = true;
            if (aimedObj == Bed3) bed3 = true;
            if (aimedObj == Bed4) bed4 = true;

            if (bed1 && bed2 && bed3 && bed4 && QuestLog.GetQuestEntryState("Room 3", 2) == QuestState.Active)
            {
                DialogueManager.StartConversation("Room 3");
                QuestLog.SetQuestEntryState("Room 3", 2, QuestState.Success);
                Door.GetComponent<script_WallDoor>().opened = true;
            }
        }
	}

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if(QuestLog.GetQuestEntryState("Room 3", 1) == QuestState.Active)
            {
                DialogueManager.StartConversation("Room 3");
                QuestLog.SetQuestEntryState("Room 3", 1, QuestState.Success);
                QuestLog.SetQuestEntryState("Room 3", 2, QuestState.Active);
            }
        }
    }
}
