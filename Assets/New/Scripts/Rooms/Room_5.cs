using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Room_5 : MonoBehaviour {
    
	void Start () {
		
	}
	
	void Update () {
		
	}


    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            DialogueManager.StartConversation("Room 5");
            
        }
    }
}
