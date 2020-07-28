using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class script_WorldControl : MonoBehaviour {

    public GameObject woman;
    public GameObject man;

    public GameObject Player;
    public GameObject currentRoom;
    public GameObject lastRoom = null;
    public GameObject startingRoom;
    public GameObject[] Rooms;
    public GameObject[] NavMeshPositionsJean;
    public GameObject[] NavMeshPositionsIrene;

    void Start() {
        Rooms = GameObject.FindGameObjectsWithTag("Room");
        setRoom(startingRoom);
        updatePositions();
    }

    void Update() {

    }

    public void setRoom(GameObject room)
    {
        if (room != null)
        {
            lastRoom = currentRoom;
            currentRoom = room;
            NavMeshPositionsJean = room.GetComponent<script_Room_Control>().JeanPositions;
            NavMeshPositionsIrene = room.GetComponent<script_Room_Control>().IrenePositions;
            updatePositions();
        }
    }

    void updatePositions()
    {
        if (woman != null)
        {
            if (woman.GetComponent<script_Irene>().following == State.Following)
            {
                Vector3 womanPos = NavMeshPositionsIrene[Random.Range(0, NavMeshPositionsIrene.Length-1)].transform.position;
                woman.GetComponent<script_Irene>().setDestination(womanPos);
            } else if (woman.GetComponent<script_Irene>().following == State.Following)
            {

            }
        }

        if(man != null)
        {
            if (man.GetComponent<script_Jean>().following == State.Following)
            {
                Vector3 manPos = NavMeshPositionsJean[Random.Range(0, NavMeshPositionsJean.Length-1)].transform.position;
                man.GetComponent<script_Jean>().setDestination(manPos);
            }
        }

        
       
    }
}
