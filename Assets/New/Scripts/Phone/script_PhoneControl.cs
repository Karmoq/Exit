using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;


public enum PhoneMode
{
    Free, Hidden, Locked, MainMenu, Camera, Gallery, Calls, Messages
}

public class script_PhoneControl : MonoBehaviour
{
    public GameObject Player;
    public GameObject Phone;
    public Vector3 DownPos;
    public Vector3 DownRot;

    public Vector3 MainMenuPos;
    public Vector3 MainMenuRot;

    public Vector3 CameraPos;
    public Vector3 CameraRot;

    public PhoneMode mode = PhoneMode.Locked;

    public Vector3 currentPos;
    public Vector3 currentRot;

    public GameObject MainMenu;
    public GameObject Camera;
    public GameObject Gallery;
    public GameObject LockScreen;
    public GameObject Calls;

    public GameObject[] menues;


    void Start()
    {
        currentPos = DownPos;
        currentRot = DownRot;

        menues = new GameObject[] { MainMenu, Camera, Gallery, LockScreen, Calls };
    }

    void Update()
    {
        switch (mode)
        {
            case PhoneMode.Locked:
                updateLockScreen();
                updatePos();
                break;
            case PhoneMode.MainMenu:
                updateMainMenu();
                updatePos();
                break;
            case PhoneMode.Camera:
                updateCamera();
                updatePos();
                break;
            case PhoneMode.Gallery:
                updateGallery();
                updatePos();
                break;
            case PhoneMode.Calls:
                updateCalls();
                updatePos();
                break;
            default:
                break;
        }
    }

    void updateLockScreen()
    {
        disableAllExc(LockScreen);
        setPos(DownPos, DownRot);
        Player.GetComponent<script_Player_Movement>().setMode(PlayerMode.Normal);
        if (Input.GetKeyDown(KeyCode.E))
        {
            mode = PhoneMode.MainMenu;
        }
    }

    void updateMainMenu()
    {
        disableAllExc(MainMenu);
        setPos(MainMenuPos, MainMenuRot);
        //Player.GetComponent<script_Player_Movement>().setMode(PlayerMode.Phone);
        if (Input.GetKeyDown(KeyCode.Escape)) mode = PhoneMode.Locked;
    }

    void updateCamera()
    {
        disableAllExc(Camera);
        setPos(CameraPos, CameraRot);
        Player.GetComponent<script_Player_Movement>().setMode(PlayerMode.Normal);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            mode = PhoneMode.MainMenu;
        }
        if (Input.GetMouseButtonDown(0))
        {
            Camera.GetComponent<script_Camera>().takePhoto();
        }
    }

    void updateGallery()
    {
        disableAllExc(Gallery);
        setPos(CameraPos, CameraRot);
        //Player.GetComponent<script_Player_Movement>().setMode(PlayerMode.Phone);
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            mode = PhoneMode.MainMenu;
        }
    }

    void updateCalls()
    {
        disableAllExc(Calls);
        setPos(MainMenuPos, MainMenuRot);
        //Player.GetComponent<script_Player_Movement>().setMode();
        if (Input.GetKeyDown(KeyCode.Escape))
        {
            mode = PhoneMode.MainMenu;
        }
    }

    

    void updatePos()
    {
        transform.localPosition = BasicFunctions.moveSmooth(transform.localPosition, currentPos, 5f);
        transform.localEulerAngles = BasicFunctions.moveSmooth(transform.localEulerAngles, currentRot, 5f);
    }

    void setPos(Vector3 pos, Vector3 rot)
    {
        currentPos = pos;
        currentRot = rot;
    }


    private void disableAllExc(GameObject exception)
    {
        foreach (GameObject obj in menues)
        {
            if (obj != exception)
            {
                obj.SetActive(false);
            }
        }
        exception.SetActive(true);
    }

    public void openCamera()
    {
        mode = PhoneMode.Camera;
    }
    public void openCalls()
    {
        mode = PhoneMode.Calls;
    }
    public void openMessages()
    {
        mode = PhoneMode.Messages;
    }
    public void openGallery()
    {
        mode = PhoneMode.Gallery;
        Gallery.GetComponent<script_Gallery>().loadPictures();
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (mode == PhoneMode.Free)
        {
            if(collision.gameObject.tag == "Player")
            {
                GetComponent<Rigidbody>().isKinematic = true;
                mode = PhoneMode.Locked;
                transform.parent = Phone.transform;
                gameObject.GetComponentInChildren<BoxCollider>().enabled = false;
                QuestLog.SetQuestEntryState("Room 7", 2, QuestState.Success);
            }
        }
    }
}
