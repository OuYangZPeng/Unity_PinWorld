using UnityEngine;

namespace Gameplay.Scenes
{
	[ExecuteInEditMode]
	public class TravelDebugSplineDrawer : MonoBehaviour
	{
		[SerializeField]
		private LevelTravelSceneController _travelSceneController;

		[SerializeField]
		private Transform _debugCameraPos;

		[SerializeField]
		private Transform _debugCameraTangent;
	}
}
