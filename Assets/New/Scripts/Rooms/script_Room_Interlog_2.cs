using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
using UnityEngine.AI;

public class script_Room_Interlog_2 : MonoBehaviour {

    public GameObject[] Rooms;
    public GameObject HospitalRoof;
    public GameObject Door;
    public GameObject Player;
    public Transform PlayerJumpPos;
    public Transform PlayerResetPos;

    public float counter = 0;
    public bool count = false;

	void Start () {
		
	}
	
	void Update () {
        if (count) counter += Time.deltaTime;

        if(counter >= 2 && QuestLog.GetQuestEntryState("Interlog 2", 2) == QuestState.Success)
        {
            Player.GetComponent<Rigidbody>().AddForce(new Vector3(0, 1, 2));
            resetPlayer();
        }

        if (Input.GetKeyDown(KeyCode.R))
        {
            resetPlayer();
        }
	}

    public void resetPlayer()
    {
        Player.transform.position = PlayerResetPos.position;
        Player.GetComponent<script_Player_Movement>().enabled = true;
        Player.GetComponent<NavMeshAgent>().enabled = false;

        foreach (GameObject room in Rooms)
        {
            room.SetActive(true);
            HospitalRoof.SetActive(false);
        }
    }

    public void jump()
    {
        count = true;
        QuestLog.SetQuestEntryState("Interlog 2", 2, QuestState.Success);
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            if(QuestLog.GetQuestEntryState("Interlog 2", 1) == QuestState.Active)
            {
                foreach (GameObject room in Rooms)
                {
                    room.SetActive(false);
                }
                HospitalRoof.SetActive(true);
                Door.GetComponent<script_WallDoor>().setDoor(true);
                
                QuestLog.SetQuestEntryState("Interlog 2", 1, QuestState.Success);
            }
        }
    }
}
