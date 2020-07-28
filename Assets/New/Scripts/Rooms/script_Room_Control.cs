using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class script_Room_Control : MonoBehaviour {

    public GameObject[] JeanPositions = new GameObject[0];
    public GameObject[] IrenePositions = new GameObject[0];
    public bool playerInside = false;
    public GameObject WorldControl;

	void Awake () {
        int a = 0;
		foreach(Transform child in transform)
        {
            if (child.tag == "JeanPosition"){
                JeanPositions = BasicFunctions.addObj(JeanPositions, child.gameObject);
            }
            if(child.tag == "IrenePosition")
            {
                IrenePositions = BasicFunctions.addObj(IrenePositions, child.gameObject);
            }
        }
        WorldControl = GameObject.Find("WorldControl");
    }
	
	void Update () {
        playerInside = false;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Player")
        {
            WorldControl.GetComponent<script_WorldControl>().setRoom(this.gameObject);
            playerInside = true;
        }
    }

    
}
