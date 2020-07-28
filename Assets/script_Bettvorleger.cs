using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Bettvorleger : MonoBehaviour
{

	public GameObject RoomControl;

	void Start()
	{

	}

	void Update()
	{

	}

	private void OnTriggerStay(Collider other)
	{
		Debug.Log(other.tag);
		if (other.tag == "Jean")
		{
			RoomControl.GetComponent<BedRoom>().JeanArrivedAtBed();
		}
		if (other.tag == "Irene")
		{
			RoomControl.GetComponent<BedRoom>().IreneArrivedAtBed();
		}
	}
}
