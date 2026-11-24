using Gameplay.GameInput;
using UnityEngine;

namespace Gameplay.Water
{
	public class WaveSimulatorInput : MonoBehaviour
	{
		[SerializeField]
		private WaveSimulator _waveSimulator;

		[SerializeField]
		private WaterCursorSound _waterCursorSound;

		[SerializeField]
		private LayerMask _raycastMask;

		[SerializeField]
		private float _inputWorldRadius;

		[SerializeField]
		private float _strengthIdle;

		[SerializeField]
		private float _strengthDragging;

		[SerializeField]
		private bool _disableWhileDragObject;

		[SerializeField]
		private float _clickDuration;

		[SerializeField]
		private float _clickStrength;

		[SerializeField]
		private AnimationCurve _strengthCurveByDepth;

		[SerializeField]
		private AnimationCurve _clickStrengthCurve;

		[SerializeField]
		private BaseSoundSFX _clickSound;

		private GameInputController _gameInputController;

		private PauseStateController _pauseStateController;

		private GameCameraController _gameCameraController;

		private Camera _camera;

		private Vector2? _prevRaycastUvPos;

		private float _clickTime;

		private float _volumeMultiplier;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnSimulationUpdate()
		{
		}

		private void SetWaterVolume(float value)
		{
		}
	}
}
