using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class NavToAnim : MonoBehaviour
{
	public Animator animator;
	public NavMeshAgent navAgent;

	public void Update()
	{

		animator.SetFloat("Velocity", navAgent.velocity.magnitude);
	}
}
