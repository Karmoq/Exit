using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WorldControl : MonoBehaviour
{

	public GameObject woman;
	public GameObject man;

	public GameObject Player;
	public script_Room_Control currentRoom;
	public script_Room_Control lastRoom = null;
	public script_Room_Control startingRoom;
	public GameObject[] allRooms;
	public GameObject[] NavMeshPositionsJean;
	public GameObject[] NavMeshPositionsIrene;

	void Start()
	{
		allRooms = GameObject.FindGameObjectsWithTag("Room");
		SetRoom(startingRoom);
		updatePositions();
	}

	void Update()
	{

	}

	public void SetRoom(script_Room_Control room)
	{
		if (room != null)
		{
			lastRoom = currentRoom;
			currentRoom = room;
			NavMeshPositionsJean = room.JeanPositions;
			NavMeshPositionsIrene = room.IrenePositions;
			updatePositions();
		}
	}

	void updatePositions()
	{
		if (woman != null)
		{
			if (woman.GetComponent<Irene>().following == State.Following)
			{
				Vector3 womanPos = NavMeshPositionsIrene[Random.Range(0, NavMeshPositionsIrene.Length - 1)].transform.position;
				woman.GetComponent<Irene>().setDestination(womanPos);
			}
			else if (woman.GetComponent<Irene>().following == State.Following)
			{

			}
		}

		if (man != null)
		{
			if (man.GetComponent<Jean>().following == State.Following)
			{
				Vector3 manPos = NavMeshPositionsJean[Random.Range(0, NavMeshPositionsJean.Length - 1)].transform.position;
				man.GetComponent<Jean>().setDestination(manPos);
			}
		}



	}
}
