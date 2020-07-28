using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Irene : MonoBehaviour, Interactable {

    public State following = State.Following;
    public Transform POI;

	void Start () {
		
	}
	
	void Update () {
		if(POI != null && !GetComponent<script_AgentToAnimation>().shouldMove)
        {
            Vector3 lookPos = POI.position - transform.position;
            lookPos.y = 0;
            Quaternion goalRotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(transform.rotation, goalRotation, Time.deltaTime*3);
        }
	}

    public void setDestination(Vector3 pos)
    {
        GetComponent<UnityEngine.AI.NavMeshAgent>().SetDestination(pos);
    }

    public void setPOI (Transform poi)
    {
        POI = poi;
        GetComponent<script_AgentToAnimation>().POI = poi;
    }

    public void interact()
    {
    }

    public void interact(float distance)
    {
        interact();
    }
}

public enum State
{
    Controlled,
    Following
}
