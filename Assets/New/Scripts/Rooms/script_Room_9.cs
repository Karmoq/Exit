using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Room_9 : MonoBehaviour {

    public GameObject Jean;

	void Start () {
		
	}
	
	
	void Update () {
		
	}

    private void OnTriggerEnter(Collider other)
    {
        if(other.tag == "Player")
        {
            //Jean.GetComponent<script_Jean>().following = FollowState.Normal;
        }
    }
}
