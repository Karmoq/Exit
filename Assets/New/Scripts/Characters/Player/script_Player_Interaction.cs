using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class script_Player_Interaction : MonoBehaviour {

    public Camera Camera;
    public LayerMask mask;
    public Transform aimedObject;
    public GameObject carryObject;
    public float aimedObjectDistance;
    public GameObject carryPos;
    Vector3 carryPosLast;

    void Start () {
		
	}
	
	void Update () {
        interact();
	}

    void interact()
    {
        Ray screenRay = Camera.ScreenPointToRay(new Vector3(Screen.width / 2, Screen.height / 2, 0));

        RaycastHit hitInfo;

        if (Physics.Raycast(screenRay, out hitInfo, 500, mask))
        {
            aimedObject = hitInfo.transform;
            aimedObjectDistance = hitInfo.distance;
        }

        if (aimedObject != null)
        {
            if (Input.GetMouseButtonDown(0))
            {
                if (aimedObject.tag == "Interactable")
                {
                    aimedObject.transform.GetComponent<Interactable>().interact(aimedObjectDistance);
                }
                if (aimedObject.tag == "Movable")
                {
                    carryObject = aimedObject.gameObject;
                    carryObject.GetComponent<Rigidbody>().isKinematic = true;
                }
                if(aimedObject.tag == "ResponseButton")
                {
                    aimedObject.GetComponent<Button>().onClick.Invoke();
                }
                
            }

            if (Input.GetMouseButton(0))
            {
                if (carryObject != null)
                {
                    carryObject.transform.position = BasicFunctions.moveSmooth(carryObject.transform.position, carryPos.transform.position, 5f);
                    carryPosLast = carryObject.transform.position;
                }
            }

            if (Input.GetMouseButtonUp(0))
            {
                if (carryObject != null)
                {
                    carryObject.GetComponent<Rigidbody>().isKinematic = false;
                    carryObject.GetComponent<Rigidbody>().velocity = (carryPos.transform.position - carryPosLast)*10;
                    carryObject = null;
                }
            }

            if(aimedObject.tag == "ResponseButton")
            {
                aimedObject.GetComponent<script_ResponseButton>().highlight();
            }
        }


    }
}
