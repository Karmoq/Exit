using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class script_ParticleSystem : MonoBehaviour {

    public GameObject[] Particles = new GameObject[1];
    public bool playing = false;
    public float spawnRate = 50; // particles per second
    public float particleCooldown;
    public float particleLifeTime = 5.0f;
    public Material[] smokeMat;

	void Start () {
        particleCooldown = 1 / spawnRate;
	}
	
	void Update () {
        //GetComponent<Light>().enabled = playing;
        if (playing)
        {
            if (particleCooldown <= 0)
            {
                GameObject part = Instantiate(Particles[Random.Range(0, Particles.Length)]);
                part.transform.position = transform.position + new Vector3(Random.Range(-1f, 1f), Random.Range(-1f, 1f), Random.Range(-1f, 1f));
                part.transform.parent = transform;
                part.GetComponent<script_Particle>().lifeTime = particleLifeTime;
                part.GetComponent<MeshRenderer>().material = smokeMat[Random.Range(0, smokeMat.Length)];
                //part.GetComponent<script_Particle>().thisObj = part;
                part.GetComponent<Rigidbody>().AddForce(new Vector3(-2, 0, Random.Range(-0.5f, 0.5f)));
                particleCooldown = 1/spawnRate;
            }
            particleCooldown -= Time.deltaTime;
        }


	}

    public void stop()
    {
        playing = false;
        foreach (script_Particle part in transform.GetComponentsInChildren<script_Particle>())
        {
            part.multiplier = 3;
        }
    }
}
