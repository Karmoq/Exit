using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class Apartment : MonoBehaviour
{

	public GameObject AHControl;
	public GameObject Irene;
	public GameObject Door;

	void Start()
	{

	}

	void Update()
	{

		if (QuestLog.GetQuestEntryState("Apartment", 1) == QuestState.Success)
		{
			Irene.GetComponent<NPCController>().setPOI(null);
		}

		if (QuestLog.GetQuestEntryState("Get to know Irene", 3) == QuestState.Success)
		{
			Door.GetComponent<DoorController>().Open(true);
		}
	}

	private void OnTriggerEnter(Collider other)
	{

		if (other.gameObject.tag == "Irene")
		{
			AHControl.GetComponent<ApartmentHallway>().IreneEntered = true;
		}

		if (other.tag == "Player")
		{
			Irene.GetComponent<NPCController>().following = State.Following;

			if (QuestLog.GetQuestEntryState("Apartment", 1) != QuestState.Success)
			{
				DialogueManager.StartConversation("Apartment");
				Irene.GetComponent<NPCController>().setPOI(Camera.main.transform);
			}
		}
	}
}
