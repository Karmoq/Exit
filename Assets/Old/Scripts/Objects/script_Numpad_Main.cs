using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class script_Numpad_Main : MonoBehaviour {

    public Text Display;
    public string toDisplay = "";
    public int[] numbers = {-1};
    public int[] code;
    public int curIndex = 0;
    public GameObject Door;
	void Awake () {
		
	}
	
	void Update () {
        Display.text = toDisplay;
	}

    public void catchNumber(int i)
    {
        numbers[curIndex] = i;
        toDisplay += i.ToString();
        curIndex += 1;
        if (curIndex > code.Length-1) {
            curIndex = 0;
            Debug.Log(checkCode());
            if (checkCode())
            {
                Door.GetComponent<script_Door>().opened = true;
            }
            resetPad();
        }
    }
    void resetPad()
    {
        numbers = new int[code.Length];
        toDisplay = "";
        curIndex = 0;
    }

    bool checkCode()
    {
        for(int a = 0; a<numbers.Length; a++)
        {
            if (numbers[a] != code[a])
            {
                return false;
            }
        }
        return true;
    }

    public void setCode(int[] numbers)
    {
        code = numbers;
        numbers = new int[code.Length];
    }
    public void setCode(int numb)
    {
        code = BasicFunctions.intToArray(numb);
        numbers = new int[code.Length];
    }
}
