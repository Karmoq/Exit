using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.IO;

public class script_Camera : MonoBehaviour
{
    public float multiplier = 1.0f;
    public int[] resolution = { 1920, 1080 };
    public Camera cam;
    public RenderTexture renderTexture;
    public GameObject Gallery;
    void Awake()
    {

    }

    void Update()
    {

    }
    public static string ScreenShotName(int width, int height)
    {
        return string.Format("{0}/Gallery/{1}.png",
                             Application.dataPath,
                             System.DateTime.Now.ToString("HH-mm-ss_dd_MM"));
    }

    public void takePhoto()
    {
        int resWidth = (int)(resolution[0] * multiplier);
        int resHeight = (int)(resolution[1] * multiplier);
        RenderTexture screenshotRT = new RenderTexture(resWidth, resHeight, 24);
        Texture2D screenshot = new Texture2D(resWidth, resHeight, TextureFormat.RGB24, false);
        cam.targetTexture = screenshotRT;
        cam.Render();
        RenderTexture.active = screenshotRT;
        screenshot.ReadPixels(new Rect(0, 0, resWidth, resHeight), 0, 0);
        byte[] bytes = screenshot.EncodeToPNG();
        string filename = ScreenShotName(resWidth, resHeight);
        File.WriteAllBytes(filename, bytes);
        Debug.Log(string.Format("Screenshot at: {0}", filename));
        cam.targetTexture = renderTexture;
    }

    
}
