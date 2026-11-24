using UnityEngine;

namespace Gameplay.Tutorial
{
	public class TutorialCameraMoveLerpHandler : MonoBehaviour
	{
		[SerializeField]
		private TutorialCameraMove _tutorialCameraMove;

		[Range(0f, 1f)]
		[SerializeField]
		private float _cameraLerpPosition;

		private void Update()
		{
		}
	}
}
