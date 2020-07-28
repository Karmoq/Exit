using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[ExecuteInEditMode]
public class DoorController : MonoBehaviour, Interactable
{

	public Animator animator;

	public bool opened = false;

	public AudioSource audioSource;

	void Start()
	{
		audioSource = GetComponent<AudioSource>();
	}

	private void Open()
	{
		animator.SetTrigger("Open");
	}

	public void Open(bool open)
	{
		animator.SetTrigger(open ? "Open" : "Close");
	}

	private void Close()
	{
		animator.SetTrigger("Close");
	}

	public void Interact()
	{
		opened = !opened;
	}

	public void Interact(float distance)
	{
		if (distance < 3) Interact();
	}

	public void TriggerAudio()
	{
		audioSource.Play();
	}
}
