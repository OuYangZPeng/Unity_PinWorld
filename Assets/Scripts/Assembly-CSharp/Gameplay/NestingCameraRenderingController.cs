using System;
using UnityEngine;

namespace Gameplay
{
	public class NestingCameraRenderingController : MonoBehaviour
	{
		[Serializable]
		public class ToggleValue<T>
		{
			[Serializable]
			public class Type : ToggleValue<T>
			{
				public Type(T defaultValue)
					: base(default(T))
				{
				}
			}

			public T m_value;

			public bool m_enabled;

			public ToggleValue(T defaultValue)
			{
			}

			public ToggleValue(bool enabled, T defaultValue)
			{
			}
		}

		[Serializable]
		public class Settings
		{
			public ToggleValue<Color>.Type backgroundColor;

			public ToggleValue<CameraClearFlags>.Type clearFlags;
		}

		[HideInInspector]
		[SerializeField]
		private bool _initialized;

		[SerializeField]
		private Settings _settings;

		private GameCameraController _gameCameraController;

		private Camera _camera;

		protected Camera m_camera => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void Apply(Settings settings)
		{
		}
	}
}
