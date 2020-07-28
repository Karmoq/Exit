using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class script_RoomEnd : MonoBehaviour
{

	public GameObject DoorLeft;
	public GameObject DoorMiddle;
	public GameObject DoorRight;
	public GameObject Irene;
	public GameObject Jean;


	private void OnTriggerEnter(Collider other)
	{
		if (other.tag == "Player")
		{
			DoorLeft.GetComponent<DoorController>().Open(true);
			DoorMiddle.GetComponent<DoorController>().Open(true);
			DoorRight.GetComponent<DoorController>().Open(true);

			Irene.GetComponent<NPCController>().following = State.Controlled;
			Irene.GetComponent<NavMeshAgent>().destination = DoorLeft.transform.position;

			Jean.GetComponent<Jean>().following = State.Controlled;
			Jean.GetComponent<NavMeshAgent>().destination = DoorMiddle.transform.position;
		}
	}
}
