using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class WorldControl : MonoBehaviour
{

	public static WorldControl singleton;

	public GameObject woman;
	public GameObject man;

	public GameObject Player;
	public RoomControl currentRoom;
	public RoomControl lastRoom = null;
	public RoomControl startingRoom;
	public GameObject[] allRooms;
	public GameObject[] NavMeshPositionsJean;
	public GameObject[] NavMeshPositionsIrene;

	private void Awake()
	{
		singleton = this;
	}

	void Start()
	{
		allRooms = GameObject.FindGameObjectsWithTag("Room");
		SetRoom(startingRoom);
		updatePositions();
	}

	void Update()
	{

	}

	public void SetRoom(RoomControl room)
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
			if (woman.GetComponent<NPCController>().following == State.Following)
			{
				Vector3 womanPos = NavMeshPositionsIrene[Random.Range(0, NavMeshPositionsIrene.Length - 1)].transform.position;
				woman.GetComponent<NPCController>().setDestination(womanPos);
			}
			else if (woman.GetComponent<NPCController>().following == State.Following)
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
