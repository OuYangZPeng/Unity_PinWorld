using UnityEngine;

namespace Gameplay.Scenes.LakeStars
{
	public class StarLightHandler : MonoBehaviour
	{
		[SerializeField]
		private Light _light;

		[SerializeField]
		private float _posMin;

		[SerializeField]
		private float _posMax;

		[SerializeField]
		private AnimationCurve _intensityCurve;

		private Transform _transform;

		private float _initialIntensity;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Update()
		{
		}
	}
}
