using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_DoorModel : MonoBehaviour, Interactable {

    public GameObject DoorControl;
    void Start () {
		
	}

    void Update () {
		
	}

    public void interact()
    {
        DoorControl.GetComponent<Interactable>().interact();
    }
    public void interact(float distance)
    {
        if(distance <= 5f) DoorControl.GetComponent<Interactable>().interact(distance);
    }
}
