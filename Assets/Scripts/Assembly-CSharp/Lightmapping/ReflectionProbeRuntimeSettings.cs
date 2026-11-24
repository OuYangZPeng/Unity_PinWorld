using UnityEngine;

namespace Lightmapping
{
	[RequireComponent(typeof(ReflectionProbe))]
	public class ReflectionProbeRuntimeSettings : MonoBehaviour
	{
		[SerializeField]
		private Vector3 _size;

		[SerializeField]
		private Vector3 _center;

		private ReflectionProbe _reflectionProbe;

		private void Awake()
		{
		}
	}
}
