using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class script_RoomEnd : MonoBehaviour {

    public GameObject DoorLeft;
    public GameObject DoorMiddle;
    public GameObject DoorRight;
    public GameObject Irene;
    public GameObject Jean;


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            DoorLeft.GetComponent<script_WallDoor>().setDoor(true);
            DoorMiddle.GetComponent<script_WallDoor>().setDoor(true);
            DoorRight.GetComponent<script_WallDoor>().setDoor(true);

            Irene.GetComponent<script_Irene>().following = State.Controlled;
            Irene.GetComponent<NavMeshAgent>().destination = DoorLeft.transform.position;

            Jean.GetComponent<script_Jean>().following = State.Controlled;
            Jean.GetComponent<NavMeshAgent>().destination = DoorMiddle.transform.position;
        }
    }
}
