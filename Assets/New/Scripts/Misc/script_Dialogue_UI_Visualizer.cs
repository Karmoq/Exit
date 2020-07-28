using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using PixelCrushers.DialogueSystem;

public class script_Dialogue_UI_Visualizer : MonoBehaviour {

    public GameObject Player;
    public GameObject Irene;
    public GameObject Jean;
    public GameObject ResponseMenu;
    public GameObject PlayerSubtitle;
    public Transform PlayerSubtitleTrans;


    public GameObject currentConversant;

	void Awake () {
	}


    void Update()
    {
        if (DialogueLua.GetVariable("CurrentSpeaker").AsString == "Irene")
        {
            transform.SetParent(Irene.transform);
            transform.localPosition = new Vector3(0, 2, 0);
        }
        else if (DialogueLua.GetVariable("CurrentSpeaker").AsString == "Jean")
        {
            transform.SetParent(Jean.transform);
            transform.localPosition = new Vector3(0, 2, 0);
        }

        
        transform.LookAt(Player.transform);
        transform.Rotate(Vector3.up, 180f);
        foreach (Transform trans in ResponseMenu.GetComponentInChildren<Transform>())
        {
            foreach (Transform trans2 in ResponseMenu.GetComponentInChildren<Transform>())
            {
                trans2.LookAt(Player.transform);
                trans2.Rotate(Vector3.up, 180f);

            }
        }
    }
    
}
