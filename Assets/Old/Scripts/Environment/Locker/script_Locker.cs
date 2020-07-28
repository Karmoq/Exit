using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class script_Locker : MonoBehaviour {

    public Text textField;
    public int number;

	void Start () {
		
	}
	
	void Update () {
		
	}

    public void setNumber(int number)
    {
        this.number = number;
        textField.text = "" + number;
        this.name = "Locker " + number;
    }

    public int getNumber()
    {
        return number;
    }
}
