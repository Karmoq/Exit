using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_WelcomeMat : MonoBehaviour {

    public GameObject AHControl;

    private void OnTriggerEnter(Collider other)
    {
        //if(QuestLog.GetQuestEntryState("ApartmentHall", 1) == QuestState.Active) {
            if (other.tag == "Player")
            {
                AHControl.GetComponent<script_ApartmentHallway>().IreneEntered = true;
            }
        //}
    }
}
