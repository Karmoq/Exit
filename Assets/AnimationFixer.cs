using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class AnimationFixer : MonoBehaviour
{
	public AnimationClip clip;


	[ContextMenu("Fix Clip")]
	private void Fix()
	{

		foreach (var binding in AnimationUtility.GetCurveBindings(clip))
		{
			if (!binding.path.Contains("Pelvis/")) continue;
			if (binding.propertyName.Contains("m_LocalPosition")
			|| binding.propertyName.Contains("m_LocalScale"))
			{
				var curve = AnimationUtility.GetEditorCurve(clip, binding);
				float value = curve.keys[0].value;
				Debug.Log(value);
				for (int i = curve.keys.Length - 2; i >= 1; i--)
				{
					curve.RemoveKey(i);
				}
				AnimationUtility.SetEditorCurve(clip, binding, null);
			}
		}
	}
}
