using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Irene : MonoBehaviour, Interactable
{

	public State following = State.Following;
	public Transform POI;

	void Start()
	{

	}

	void Update()
	{
		if (POI != null && !GetComponent<AgentToAnimation>().shouldMove)
		{
			Vector3 lookPos = POI.position - transform.position;
			lookPos.y = 0;
			Quaternion goalRotation = Quaternion.LookRotation(lookPos);
			transform.rotation = Quaternion.Slerp(transform.rotation, goalRotation, Time.deltaTime * 3);
		}
	}

	public void setDestination(Vector3 pos)
	{
		GetComponent<UnityEngine.AI.NavMeshAgent>().SetDestination(pos);
	}

	public void setPOI(Transform poi)
	{
		POI = poi;
		GetComponent<AgentToAnimation>().POI = poi;
	}

	public void Interact()
	{
	}

	public void Interact(float distance)
	{
		Interact();
	}
}

public enum State
{
	Controlled,
	Following
}
