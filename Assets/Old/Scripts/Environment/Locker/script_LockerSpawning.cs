using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_LockerSpawning : MonoBehaviour {

    public GameObject[] Lockers;
    public GameObject LockerPrefab;
    public int lockerRows = 3;
    public int lockerColumns = 15;
    public int startNumber;

    public GameObject Numpad;
    public bool setting = false;

	void Start () {
        Lockers = new GameObject[lockerRows * lockerColumns];
        int current = startNumber;
        for (int a = (int)-lockerColumns/2; a < (int)lockerColumns/2; a++)
        {
            for(int b = lockerRows-1; b >= 0; b--)
            {
                GameObject newLocker = Instantiate(LockerPrefab);
                newLocker.transform.parent = this.transform;
                newLocker.transform.localPosition = new Vector3(0.85f*a, 1.3f*b, 0);
                newLocker.transform.localEulerAngles = new Vector3(-90,0,-90);
                newLocker.GetComponent<script_Locker>().setNumber(current);
                Lockers[current - startNumber] = newLocker;
                current++;
            }
        }
        if (setting)
        {
            int x = Random.Range(0, Lockers.Length - 1);
            GameObject Locker = Lockers[x];
            Numpad.GetComponent<script_Numpad_Main>().setCode(Locker.GetComponent<script_Locker>().getNumber());
            Locker.GetComponent<script_Locker>().textField.color = new Color(0, 0, 0);
        }
	}
	
	void Update () {
		
	}
}
