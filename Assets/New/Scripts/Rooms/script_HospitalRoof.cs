using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class script_HospitalRoof : MonoBehaviour {

    public GameObject Player;
    public Transform PlayerJumpPos;

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            Player.GetComponent<script_Player_Movement>().enabled = false;
            Player.GetComponent<NavMeshAgent>().enabled = true;
            Player.GetComponent<NavMeshAgent>().destination = PlayerJumpPos.position;
        }
    }
}
