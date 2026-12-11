using UnityEngine;
using UnityEngine.Rendering;
#if PINWORLD_ENABLE_URP_RENDERGRAPH
using UnityEngine.Rendering.Universal;
#endif

namespace Gameplay
{
#if PINWORLD_ENABLE_URP_RENDERGRAPH
	[RequireComponent(typeof(Volume))]
#endif
	public class VolumeSettingsHandler : MonoBehaviour
	{
		public float m_defaultExposureOffset;

		public Texture2D m_protanopiaTexture;

		public Texture2D m_deuteranopiaTexture;

		public Texture2D m_tritanopiaTexture;

		private GameSettings _gameSettings;

		private LocalGameSettings _localGameSettings;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private ColorAdjustments _colorAdjustmentsComponent;
#endif

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		private ColorLookup _colorLookup;
#endif

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnColorBlindModeChanged(int value)
		{
		}

		private void OnBrightnessChanged(float value)
		{
		}
	}
}
