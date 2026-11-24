using Configs;
using GameInput;
using Gameplay;
using UI;
using UnityEngine;

namespace Analytics
{
	public class TrackLevel : MonoBehaviour
	{

		private SceneLoadSettings _sceneLoadSettings;

		private ProjectConfig _projectConfig;

		private LevelProgressController _levelProgressController;

		private LevelCompleteHandler _levelCompleteHandler;

		private PauseStateController _pauseStateController;

		private ActiveScreenController _activeScreenController;

		private ObjectsPanel _objectsPanel;

		private int _levelNumber;

		private string _levelName;

		private float _inactiveTime;

		private InputController _inputController;

		private LevelData _levelData;

		private int _manualScrollCount;

		private Vector2Int _camInvertedBeforePause;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPanelScroll(int scrollIndexDelta)
		{
		}

		private void OnTotalLevelCompleted()
		{
		}

		private void OnPauseStateChanged(PauseStateController.State prevState, PauseStateController.State newState)
		{
		}

		private void Update()
		{
		}
	}
}
