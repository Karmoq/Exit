using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Buzzer : MonoBehaviour, Interactable {

    public GameObject Door;

	void Start () {
		
	}
	
	void Update () {

    }
    public void interact()
    {

    }
    public void interact(float distance)
    {
        if(distance <= 4) Door.GetComponent<script_Door>().opened = !Door.GetComponent<script_Door>().opened;
    }
}
