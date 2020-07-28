using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Apartment : MonoBehaviour {

    public GameObject AHControl;
    public GameObject Irene;
    public GameObject Door;

	void Start () {
		
	}
	
	void Update () {
		
        if(QuestLog.GetQuestEntryState("Apartment", 1) == QuestState.Success)
        {
            Irene.GetComponent<script_Irene>().setPOI(null);
        }

        if(QuestLog.GetQuestEntryState("Get to know Irene", 3) == QuestState.Success)
        {
            Door.GetComponent<script_WallDoor>().setDoor(true);
        }
	}

    private void OnTriggerEnter(Collider other)
    {

        if (other.gameObject.tag == "Irene")
        {
            AHControl.GetComponent<script_ApartmentHallway>().IreneEntered = true;
        }

        if(other.tag == "Player")
        {
            Irene.GetComponent<script_Irene>().following = State.Following;

            if(QuestLog.GetQuestEntryState("Apartment", 1) != QuestState.Success)
            {
                DialogueManager.StartConversation("Apartment");
                Irene.GetComponent<script_Irene>().setPOI(Camera.main.transform);
            }
        }
    }
}
