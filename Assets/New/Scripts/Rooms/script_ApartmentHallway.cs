using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
using UnityEngine.AI;

public class script_ApartmentHallway : MonoBehaviour {

    public GameObject Door;
    public GameObject ParticleEffect;
    public GameObject Irene;
    public Transform IreneNextRoom;
    public bool IreneEntered = false;

    public float counter = 0;
    bool count = false;

	void Start () {
		
	}

    void Update() {
        if (IreneEntered && QuestLog.GetQuestEntryState("ApartmentHallway", 1) != QuestState.Success)
        {
            QuestLog.SetQuestEntryState("ApartmentHallway", 1, QuestState.Success);
            QuestLog.SetQuestEntryState("ApartmentHallway", 2, QuestState.Active);
        }


        if(QuestLog.GetQuestEntryState("ApartmentHallway", 2) == QuestState.Active)
        {
            Door.GetComponent<script_WallDoor>().setDoor(false);
            ParticleEffect.GetComponent<script_ParticleSystem>().stop();
            ParticleEffect.GetComponent<AudioSource>().Stop();
            QuestLog.SetQuestEntryState("ApartmentHallway", 2, QuestState.Success);
        }

        if(QuestLog.GetQuestEntryState("ApartmentHallway", 3) == QuestState.Active && !DialogueManager.IsConversationActive)
        {
            count = true;
        }

        if (counter >= 2)
        {
            if (!DialogueManager.IsConversationActive && QuestLog.GetQuestEntryState("ApartmentHallway", 3) == QuestState.Active)
            {
                DialogueManager.StartConversation("ApartmentHallway");
            }
        }

        if (QuestLog.GetQuestEntryState("ApartmentHallway", 4) == QuestState.Active && counter >= 5)
        {
            Door.GetComponent<script_WallDoor>().setDoor(true);
            count = false;
            QuestLog.SetQuestEntryState("ApartmentHallway", 4, QuestState.Success);
        }

        if (count) counter += Time.deltaTime;
	}

    public void closeDoor()
    {
        Door.GetComponent<script_WallDoor>().setDoor(false);
        IreneEntered = true;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            if (QuestLog.GetQuestEntryState("ApartmentHallway", 1) != QuestState.Success) {
                DialogueManager.StartConversation("ApartmentHallway");
                Irene.GetComponent<script_Irene>().following = State.Controlled;
                Irene.GetComponent<NavMeshAgent>().destination = IreneNextRoom.position;
                Irene.GetComponent<NavMeshAgent>().speed = 5;
            }
        }
    }
}
