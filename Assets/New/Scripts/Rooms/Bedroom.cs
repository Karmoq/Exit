using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
using UnityEngine.AI;

public class BedRoom : MonoBehaviour
{

	public GameObject Jean;
	public GameObject Irene;
	public GameObject Door;

	public Transform JeanBedPosition;
	public Transform IreneBedPosition;

	public Transform IrenePos;
	public Transform JeanPos;


	void Start()
	{

	}


	void Update()
	{
		if (QuestLog.GetQuestEntryState("Bedroom", 3) == QuestState.Success)
		{
			Jean.GetComponent<Animator>().SetBool("Die", false);

		}


		if (QuestLog.GetQuestEntryState("Bedroom", 5) == QuestState.Active)
		{
			Jean.GetComponent<AgentToAnimation>().enabled = true;
			Jean.GetComponent<CapsuleCollider>().enabled = true;

			Irene.GetComponent<AgentToAnimation>().enabled = true;
			Irene.GetComponent<CapsuleCollider>().enabled = true;

			Jean.GetComponent<Jean>().following = State.Following;
			Irene.GetComponent<NPCController>().following = State.Following;

			Jean.GetComponent<NavMeshAgent>().destination = JeanPos.position;
			Irene.GetComponent<NavMeshAgent>().destination = IrenePos.position;

			Irene.GetComponent<Animator>().SetBool("Help", false);

			DialogueManager.StartConversation("Bedroom");
		}

		if (QuestLog.GetQuestEntryState("Bedroom", 5) == QuestState.Success)
		{
			Door.GetComponent<DoorController>().Open(true);
		}
	}


	private void OnTriggerStay(Collider other)
	{
		if (other.tag == "Jean")
		{
			if (!DialogueManager.IsConversationActive)
			{
				if (QuestLog.GetQuestEntryState("Bedroom", 1) == QuestState.Active)
				{
					DialogueManager.StartConversation("Bedroom");
					Jean.GetComponent<Jean>().following = State.Controlled;
					Jean.GetComponent<NavMeshAgent>().destination = JeanBedPosition.position;
				}
			}
		}
	}


	public void JeanArrivedAtBed()
	{
		if (QuestLog.GetQuestEntryState("Bedroom", 3) == QuestState.Active)
		{
			if (!DialogueManager.IsConversationActive)
			{
				DialogueManager.StartConversation("Bedroom");

				Jean.GetComponent<AgentToAnimation>().enabled = false;
				Jean.GetComponent<Animator>().SetBool("Die", true);
				Jean.GetComponent<CapsuleCollider>().enabled = false;

				Irene.GetComponent<NPCController>().following = State.Controlled;
				Irene.GetComponent<NavMeshAgent>().destination = IreneBedPosition.position;
			}
		}
	}

	public void IreneArrivedAtBed()
	{
		if (QuestLog.GetQuestEntryState("Bedroom", 4) == QuestState.Active)
		{
			if (!DialogueManager.IsConversationActive)
			{
				DialogueManager.StartConversation("Bedroom");

				Irene.GetComponent<AgentToAnimation>().enabled = false;
				Irene.GetComponent<Animator>().SetBool("Help", true);
				//Irene.GetComponent<CapsuleCollider>().enabled = false;

				Jean.GetComponent<Animator>().SetBool("Die", false);
			}
		}
	}
}
