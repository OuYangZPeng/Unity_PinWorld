using UnityEngine;

namespace Gameplay.Water
{
	public class WaterQualityController : MonoBehaviour
	{
		[SerializeField]
		private WaterReflectionCamera _waterReflectionCamera;

		[SerializeField]
		private WaveSimulator _waveSimulator;

		[SerializeField]
		private bool _forceEnabledAlways;

		[SerializeField]
		private float _reflectionRenderScaleLow;

		[SerializeField]
		private float _reflectionRenderScaleMedium;

		[SerializeField]
		private float _reflectionRenderScaleHigh;

		private LocalGameSettings _gameSettings;

		private const string WATER_REFLECTION_ENABLED_KEYWORD = "_WaterReflectionEnabled";

		public const string WATER_SIMULATION_ENABLED_KEYWORD = "_WaterSimulationEnabled";

		private const string WATER_REFRACTION_ENABLED_KEYWORD = "_WaterRefractionEnabled";

		private const string WATER_CAUSTICS_ENABLED_KEYWORD = "_WaterCausticsEnabled";

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnWaterReflectionsChanged(int value)
		{
		}

		private void OnWaterInteractiveChanged(bool value)
		{
		}

		private void OnWaterQualityChanged(int quality)
		{
		}
	}
}
