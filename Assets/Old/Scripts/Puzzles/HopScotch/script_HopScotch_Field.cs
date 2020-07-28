using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_HopScotch_Field : MonoBehaviour {

    public int FieldNumber;

	void Start () {
		
	}
	
	void Update () {
		
	}

    private void OnTriggerEnter(Collider other)
    {
        //if(other.tag == "NPC" || other.tag == "Player")
        //{
            Debug.Log(other.tag);
            transform.parent.GetComponent<script_HopScotch>().catchNumber(FieldNumber);
        //}
    }
}
