using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_Particle : MonoBehaviour {
    
    public float lifeTime = 1;
    private Rigidbody rb;
    private float maxLifeTime;
    public float startSize = 0.5f;
    public float endSize = 1.5f;
    public float multiplier = 1;

    void Start () {
        rb = GetComponent<Rigidbody>();
        maxLifeTime = lifeTime;
	}
	
	void Update () {
        float lifeTimePerc = lifeTime/maxLifeTime;
        float size = endSize + (startSize - endSize) * lifeTimePerc;
        transform.localScale = new Vector3(size, size, size);

        if(lifeTime <= -1)
        {
            Destroy(gameObject);
        }

        Color col = GetComponent<MeshRenderer>().material.color;
        col.a = (lifeTime / 10) -0.2f;
        col.a = BasicFunctions.clamp(col.a, 0, 1);
        GetComponent<MeshRenderer>().material.color = col;

        rb.AddForce(new Vector3(0, 5f, 0));
        lifeTime -= Time.deltaTime*multiplier;
	}
}
