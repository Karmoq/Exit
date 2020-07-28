using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;


public class script_Jean : MonoBehaviour, Interactable
{

    public State following = State.Following;
    public Transform POI;

    void Start()
    {

    }

    void Update()
    {
        if (POI != null && !GetComponent<script_AgentToAnimation>().shouldMove)
        {
            Vector3 lookPos = POI.position - transform.position;
            lookPos.y = 0;
            Quaternion goalRotation = Quaternion.LookRotation(lookPos);
            transform.rotation = Quaternion.Slerp(transform.rotation, goalRotation, Time.deltaTime * 3);
        }
    }

    public void setDestination(Vector3 pos)
    {
        GetComponent<NavMeshAgent>().SetDestination(pos);
    }

    public void setPOI(Transform poi)
    {
        POI = poi;
    }

    public void interact()
    {
    }

    public void interact(float distance)
    {
        interact();
    }
}
