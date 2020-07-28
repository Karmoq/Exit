using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavMeshTarget : MonoBehaviour
{
	public NavMeshAgent agent;

	public Transform target;

	private void Awake()
	{
		agent = GetComponent<NavMeshAgent>();
	}

	public void Update()
	{
		agent.destination = target.transform.position;
	}
}
