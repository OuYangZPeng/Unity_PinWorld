using Gameplay.Objects;
using UnityEngine;
using UnityEngine.Serialization;

namespace Gameplay.Scenes.Lake
{
	public class LakePolaroidCameraTransitionHandler : MonoBehaviour
	{
		[SerializeField]
		private NestingObject _polaroidNestingObject;

		[SerializeField]
		private CurveScriptableObject _autorotateTargetCurve;

		[FormerlySerializedAs("_leftHintCameraPos")]
		[SerializeField]
		private HintCameraPosInfo _cameraPosInfo;

		private GameCameraController _gameCameraController;

		private bool _needToTransition;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPolaroidUnlock()
		{
		}

		private void StartTransition()
		{
		}
	}
}
