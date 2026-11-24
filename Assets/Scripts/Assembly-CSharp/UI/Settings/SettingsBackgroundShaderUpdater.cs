using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings
{
	[RequireComponent(typeof(RawImage))]
	public class SettingsBackgroundShaderUpdater : MonoBehaviour
	{
		[SerializeField]
		private float _timeOffset;

		private static readonly int UNSCALED_TIME;

		private RawImage _rawImage;

		private Material _material;

		private float _time;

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
