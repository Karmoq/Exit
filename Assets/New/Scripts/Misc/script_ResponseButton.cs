using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class script_ResponseButton : MonoBehaviour {
    
    public Button button;
    public Image Arrow;
    private Color goalColor;
    public Sprite imageRight;
    public Sprite imageLeft;

    public bool right;
    public float xVal;

	void Start ()
    {
        goalColor = new Color(255, 255, 255, 128);
    }

    void Update()
    {
        if (transform.localPosition.x > 0)
        {
            right = true;
            Arrow.GetComponent<Image>().sprite = imageRight;
            Arrow.transform.localPosition = new Vector3(-420, 0, 0);
        }
        else if(transform.localPosition.x < 0)
        {
            right = false;
            Arrow.GetComponent<Image>().sprite = imageLeft;
            Arrow.transform.localPosition = new Vector3(420, 0, 0);
        }
        GetComponent<Image>().color = Color.Lerp(GetComponent<Image>().color, goalColor, 0.1f);
        goalColor = new Color(255,255,255,128);
    }

    public void highlight()
    {
        goalColor = new Color(255,255,255,255);
    }
}
