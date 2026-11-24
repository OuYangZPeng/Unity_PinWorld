using Gameplay.JellyJoints;
using UnityEngine;

namespace Gameplay.Objects
{
	public class NestingObjectZoomView : MonoBehaviour
	{
		[SerializeField]
		private Transform _iconTransform;

		[SerializeField]
		private float _animSpring;

		[SerializeField]
		private float _animDrag;

		private float _iconScale;

		private float _initialScale;

		private bool _visible;

		private SecondOrderDynamicsFloat _scaleSolver;

		private void Awake()
		{
		}

		public void SetVisible(bool visible)
		{
		}

		private void Update()
		{
		}

		private void OnValueChanged()
		{
		}
	}
}
