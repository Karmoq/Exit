using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class Preapartment : MonoBehaviour
{

	public GameObject Door;
	public GameObject Irene;

	public GameObject PlayerHead;

	// Use this for initialization
	void Start()
	{

	}

	// Update is called once per frame
	void Update()
	{
		if (Input.GetKeyDown(KeyCode.Alpha1))
		{
			DialogueManager.StartConversation("Preapartment");
			Irene.GetComponent<Irene>().setPOI(PlayerHead.transform);

		}

		if (Input.GetKeyDown(KeyCode.Alpha3))
		{
			Irene.GetComponent<Animator>().Play("Cough");
		}


		if (QuestLog.GetQuestEntryState("Preapartment", 1) == QuestState.Success || Input.GetKeyDown(KeyCode.Y))
		{
			Door.GetComponent<WallDoor>().setDoor(true);
		}

		if (Input.GetKeyDown(KeyCode.V)) Door.GetComponent<WallDoor>().setDoor(false);
	}
}
