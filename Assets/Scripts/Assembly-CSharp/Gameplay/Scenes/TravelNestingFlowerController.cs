using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class TravelNestingFlowerController : MonoBehaviour
	{
		[SerializeField]
		private float _minPreferredDistance;

		[SerializeField]
		private Vector3 _coneVector;

		[SerializeField]
		private float _coneAngle;

		[SerializeField]
		private CurveScriptableObject _autorotateTargetCurve;

		private GameCameraController _gameCameraController;

		private HintSystem _hintSystem;

		private ObjectsPanel _objectsPanel;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnHintStateChanged(HintSystem.State prevState, HintSystem.State newState)
		{
		}
	}
}
