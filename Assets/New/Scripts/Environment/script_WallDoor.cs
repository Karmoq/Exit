using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class script_WallDoor : MonoBehaviour, Interactable {

    public Vector3 goalPos;
    public float openPos = -4.5f;
    public float closedPos = -0.5f;
    

    public bool opened = false;
    public bool moving = false;
    
    public AudioSource audio;

	void Start () {
        goalPos = transform.position;
        audio = GetComponent<AudioSource>();
	}

    void Update()
    {
        if (opened) open();
        else close();


        if (Vector3.Distance(transform.localPosition, goalPos) > 0.005f)
        {
            moving = true;
            Vector3 pos = transform.localPosition;
            pos = goalPos;
            transform.localPosition = pos;
        }
        else
        {
            moving = false;
            audio.Stop();
        }
    }

    private void open()
    {
        goalPos = BasicFunctions.moveSmooth(goalPos, new Vector3(0, openPos, 0), 3f);
    }

    private void close()
    {
        goalPos = BasicFunctions.moveSmooth(goalPos, new Vector3(0, closedPos, 0), 3f);
    }

    public void interact()
    {
        opened = !opened;
    }

    public void interact(float distance)
    {
        if (distance < 3) interact();
    }

    public void setDoor(bool b)
    {
        if (opened != b)
        {
            opened = b;
            if (b) audio.pitch = 0.5f;
            else audio.pitch = -0.5f;
            audio.Play();
        }
    }

}
