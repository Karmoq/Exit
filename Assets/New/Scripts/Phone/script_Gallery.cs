using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using System.IO;

public class script_Gallery : MonoBehaviour {

    public Texture2D[] Pictures = { };
    public RawImage rawImage;
    public int currentPictureIndex = 0;

	void Start () {
        rawImage = GetComponent<RawImage>();
    }
	
	void Update () {
        if (Input.GetKeyDown(KeyCode.D) && currentPictureIndex < Pictures.Length - 1) currentPictureIndex++;
        if (Input.GetKeyDown(KeyCode.A)&&currentPictureIndex >= 1) currentPictureIndex--;


        rawImage.texture = Pictures[currentPictureIndex];
    }

    public void loadPictures()
    {
        string path = Application.dataPath;
        string[] paths = Directory.GetFiles(path + "/Gallery", "*.png");
        Debug.Log(paths.Length);
        Pictures = new Texture2D[paths.Length];
        for (int a = 0; a < paths.Length; a++)
        {
            Texture2D tempTex = new Texture2D(1, 1);
            tempTex.LoadImage(File.ReadAllBytes(paths[a]));
            Pictures[a] = tempTex;
        }
    }

    public void deletePicture()
    {
        string name = Pictures[currentPictureIndex].name;
        File.Delete(Application.dataPath + "/Gallery/" + name);
    }
}
