using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Ben
{
	public class LilyObjectsStarter : MonoBehaviour
	{
		[SerializeField]
		private float _pos2;

		[SerializeField]
		private float _pos3;

		[SerializeField]
		private AnimationOnBezierCurve _component1;

		[SerializeField]
		private AnimationOnBezierCurve _component2;

		[SerializeField]
		private AnimationOnBezierCurve _component3;

		private bool _activated;

		public void Activate()
		{
		}

		private void Update()
		{
		}
	}
}
