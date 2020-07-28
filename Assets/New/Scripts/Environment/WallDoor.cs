using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class WallDoor : MonoBehaviour, Interactable
{

	public Vector3 goalPos;
	public float openPos = -4.5f;
	public float closedPos = -0.5f;


	public bool opened = false;
	public bool moving = false;

	public AudioSource audioSource;

	void Start()
	{
		goalPos = transform.position;
		audioSource = GetComponent<AudioSource>();
	}

	void Update()
	{
		if (opened) open();
		else close();


		if (Vector3.Distance(transform.localPosition, goalPos) > 0.005f)
		{
			moving = true;
			Vector3 pos = transform.localPosition;
			pos = goalPos;
			transform.localPosition = pos;
		}
		else
		{
			moving = false;
			audioSource.Stop();
		}
	}

	private void open()
	{
		goalPos = BasicFunctions.MoveSmooth(goalPos, new Vector3(0, openPos, 0), 3f);
	}

	private void close()
	{
		goalPos = BasicFunctions.MoveSmooth(goalPos, new Vector3(0, closedPos, 0), 3f);
	}

	public void Interact()
	{
		opened = !opened;
	}

	public void Interact(float distance)
	{
		if (distance < 3) Interact();
	}

	public void setDoor(bool b)
	{
		if (opened != b)
		{
			opened = b;
			if (b) audioSource.pitch = 0.5f;
			else audioSource.pitch = -0.5f;
			audioSource.Play();
		}
	}

}
