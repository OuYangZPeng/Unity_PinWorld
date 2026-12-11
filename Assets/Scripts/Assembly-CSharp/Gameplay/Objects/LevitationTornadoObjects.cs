using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class LevitationTornadoObjects : MonoBehaviour, IPrebakeHandler
#else
	public class LevitationTornadoObjects : MonoBehaviour
#endif
	{
		[Range(-360f, 360f)]
		[SerializeField]
		private float _rotateSpeed;

		[SerializeField]
		private Vector3 _centerOffset;

		[SerializeField]
		private AnimationCurve _rotationMultiplierByDistanceCurve;

		private readonly List<LevitationObject> _levitationObjects;

		private void OnDrawGizmosSelected()
		{
		}

		public void OnPrebake()
		{
		}

		private void Apply()
		{
		}
	}
}
