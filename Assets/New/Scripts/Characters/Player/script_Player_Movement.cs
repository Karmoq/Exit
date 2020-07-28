using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PlayerMode
{
    Normal, ControlledCamera
}

public class script_Player_Movement : MonoBehaviour {


    public GameObject Head;
    public Camera Camera;
    Rigidbody rigidBody;
    public float walkSpeed = 5;
    public float jumpStrength = 1;
    public PlayerMode mode = PlayerMode.Normal;

    bool catchM = true;

    public Transform POI;


	void Start () {
        rigidBody = GetComponent<Rigidbody>();
	}
	

	void Update () {
        switch (mode)
        {
            case PlayerMode.Normal:
                move();
                turn();
                catchMouse(catchM);
                break;
            case PlayerMode.ControlledCamera:
                catchMouse(catchM);
                updateControlledCamera();
                break;
            default:
                break;
        }

        if (Input.GetKeyDown(KeyCode.X)){
            catchM = !catchM;
        }
	}

    

    void move()
    {
        if (Input.GetKey(KeyCode.LeftShift)) walkSpeed = 10;
        else walkSpeed = 5;
        Vector3 velocity = rigidBody.velocity;
        float jumpVel = velocity.y;
        velocity = Vector3.zero;
        if (Input.GetKey(KeyCode.W)) velocity.z = walkSpeed;
        if (Input.GetKey(KeyCode.S)) velocity.z = -walkSpeed;
        if (Input.GetKey(KeyCode.D)) velocity.x = walkSpeed;
        if (Input.GetKey(KeyCode.A)) velocity.x = -walkSpeed;

        velocity = Vector3.ClampMagnitude(velocity, walkSpeed);
        velocity.y = jumpVel;
        if (Input.GetKey(KeyCode.Space)&&isGrounded()) velocity.y = jumpStrength;

        rigidBody.velocity = Quaternion.Euler(transform.eulerAngles) * velocity;
    }

    void turn()
    {
        Vector3 rotation = transform.eulerAngles;
        Vector3 headRotation = Head.transform.eulerAngles;

        //bodyrotation (right-left)
        rotation.x = 0;
        rotation.y += Input.GetAxis("Mouse X");
        rotation.z = 0;
        //headrotation (up-down)
        headRotation.x -= Input.GetAxis("Mouse Y");
        headRotation.z = 0;
        
        Head.transform.eulerAngles = headRotation;
        transform.eulerAngles = rotation;

        //Supressing turnaround
        Vector3 headRot2 = Head.transform.localEulerAngles;
        headRot2.y = 0;
        Head.transform.localEulerAngles = headRot2;
    }

    public void catchMouse(bool x)
    {
        if (x)
        {
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;
        } else
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
    }

    public void setMode(PlayerMode m)
    {
        mode = m;
    }

    bool isGrounded()
    {
        return (Physics.Raycast(transform.position, -Vector3.up, 1.5f + 0.1f)) ;
    }

    public void updateControlledCamera()
    {
        if (POI != null)
        {
            Head.transform.LookAt(POI);
        }
    }
}
