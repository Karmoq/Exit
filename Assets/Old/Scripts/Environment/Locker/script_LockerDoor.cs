using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_LockerDoor : MonoBehaviour, Interactable
{

    public GameObject Door;

    public bool unlocked = true;
    public bool opened = false;

    public float openedAngle = 100f;
    public float closedAngle = 0f;
    float rotation = 0f;

    void Start()
    {

    }

    void Update()
    {
        if (opened == true) open();
        else close();

        Door.transform.localEulerAngles = new Vector3(0, 0, rotation);
    }

    public void interact()
    {
        if (unlocked) opened = !opened;
    }
    public void interact(float distance)
    {
        if (unlocked) opened = !opened;
    }

    void open()
    {
        rotation = BasicFunctions.moveSmooth(rotation, openedAngle, 5f);
    }

    void close()
    {
        rotation = BasicFunctions.moveSmooth(rotation, closedAngle, 5f);
    }

    public bool isLocked()
    {
        return unlocked;
    }

    public bool isLocked(bool a)
    {
        unlocked = a;
        return unlocked;
    }


}
