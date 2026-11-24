using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class TravelHaystackHintHandler : MonoBehaviour
	{
		[SerializeField]
		private CurveScriptableObject _autorotateTargetCurve;

		[SerializeField]
		private GravitationObject[] _leftGravitationObjects;

		[SerializeField]
		private GravitationObject[] _rightGravitationObjects;

		[SerializeField]
		private HintCameraPosInfo _leftHintCameraPos;

		[SerializeField]
		private HintCameraPosInfo _rightHintCameraPos;

		[SerializeField]
		private Vector3 _dirToLeftObjects;

		[SerializeField]
		private Vector3 _dirToRightObjects;

		private GameCameraController _gameCameraController;

		private HintSystem _hintSystem;

		private ObjectsPanel _objectsPanel;

		private ObjectSelection _objectSelection;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnHintStateChanged(HintSystem.State prevState, HintSystem.State newState)
		{
		}

		private bool AnyObjectOnScreen(Camera cam, GravitationObject[] objects)
		{
			return false;
		}

		private bool AllObjectsPlaced(GravitationObject[] objects)
		{
			return false;
		}
	}
}
