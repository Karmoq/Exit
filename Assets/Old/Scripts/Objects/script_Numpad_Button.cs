using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Numpad_Button : MonoBehaviour, Interactable {
    public int number;
    public bool pressed = false;
    float pressedZ = 0.01f;
    float releasedZ = 0.02f;
    Vector3 currentGoal;
	void Awake() {
        currentGoal = transform.localPosition;
	}
	
	void Update () {
        animPress();
	}
    public void interact()
    {

    }
    public void interact(float distance)
    {
        if (distance <= 3)
        {
            currentGoal.z = pressedZ;
            pressed = true;
            transform.parent.gameObject.GetComponent<script_Numpad_Main>().catchNumber(number);
        }
    }

    void animPress()
    {
        transform.localPosition = moveSmooth(transform.localPosition, currentGoal, 10f);
        if (Vector3.Distance(transform.localPosition, currentGoal) <= 0.001f)
        {
            currentGoal.z = releasedZ;
            pressed = false;
        }
    }

    Vector3 moveSmooth(Vector3 current, Vector3 goal, float factor)
    {
        Vector3 translate = (goal - current) * Time.deltaTime;
        current += translate * factor;
        return current;
    }
}
