using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;
public class script_Reception_Phone : MonoBehaviour, Interactable {

    public GameObject Door;

    public GameObject chargerPos;
    public GameObject PlayerEarPos;
    
    AudioSource Audio;
    public AudioClip ringing;
    public AudioClip beeping;

    bool pickedUp = false;
    float timer = 0;
    float timePutDown = 2;

	void Start () {
        Audio = GetComponent<AudioSource>();
	}
	
	void Update () {
        if (timer - Time.deltaTime > 0) timer -= Time.deltaTime;
        else
        {
            pickedUp = false;
            if(QuestLog.GetQuestEntryState("Room 2", 5) == QuestState.Active)
            {
                DialogueManager.StartConversation("Room 2");
                QuestLog.SetQuestEntryState("Room 2", 5, QuestState.Success);
                Door.GetComponent<script_WallDoor>().opened = true;
            }
        }

        Vector3 goalPos;
        Vector3 goalRot;

        if (pickedUp)
        {
            goalPos = PlayerEarPos.transform.position;
            goalRot = PlayerEarPos.transform.eulerAngles;
        }
        else
        {
            goalPos = chargerPos.transform.position;
            goalRot = chargerPos.transform.eulerAngles;
        }

        if (Vector3.Distance(transform.position, goalPos) > 0.01f || Vector3.Distance(transform.eulerAngles, goalRot) > 0.1f)
        {
            transform.position = goalPos;//BasicFunctions.moveSmooth(transform.position, goalPos, 5f);
            transform.eulerAngles = goalRot;//BasicFunctions.moveSmooth(transform.position, goalRot, 5f);
        }

        if (pickedUp && !Audio.isPlaying)
        {
            Audio.clip = beeping;
            Audio.Play();
            
        }

        if(!Audio.isPlaying && QuestLog.GetQuestEntryState("Room 2", 4) == QuestState.Active)
        { 
            
            Audio.clip = ringing;
            Audio.Play();
        }

        if(!pickedUp && QuestLog.GetQuestEntryState("Room 2", 4) != QuestState.Active)
        {
            Audio.Stop();
        }
    }

    public void interact()
    {
        pickedUp = !pickedUp;
        if (QuestLog.GetQuestEntryState("Room 2", 4) == QuestState.Active)
        {
            QuestLog.SetQuestEntryState("Room 2", 4, QuestState.Success);
            QuestLog.SetQuestEntryState("Room 2", 5, QuestState.Active);
            Audio.clip = beeping;
            Audio.Play();
        }

        if (pickedUp)
        {
            timer = timePutDown;
        }
    }

    public void interact(float distance)
    {
        if(distance <= 3)
        {
            interact();
        }
    }
}
