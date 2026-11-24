using Gameplay.Scenes;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay
{
	public class LevelCompleteHandler : MonoBehaviour
	{
		public readonly Message m_onCurrentNestingLevelCompleted;

		public readonly Message m_onTotalLevelCompleted;

		[SerializeField]
		private UnityEvent m_onLevelPreCompletedEvent;

		[SerializeField]
		private UnityEvent m_onLevelCompletedEvent;

		[SerializeField]
		private CurveScriptableObject _overrideCameraSwitchCurve;

		private LevelSwitcher _levelSwitcher;

		private BaseObjectsPanel _objectsPanel;

		private NestingLevelManager _levelManager;

		private GameCameraController _cameraController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelProgressController _levelProgressController;

		private bool _levelCompletedCalled;

		private NestingLevelManager.NestingInfo _currentNestingInfo;

		private NestingLevelManager.NestingInfo _forceRootNestingLevel;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo currentLevel)
		{
		}

		private void OnLateObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void OnAutoPlacingChanged(bool value)
		{
		}

		private void OnDebugPlacingChanged(bool value)
		{
		}

		private void OnCurrentNestingLevelCompleted()
		{
		}

		private void OnRootNestingLevelCompleted()
		{
		}

		public void ForceLevelComplete()
		{
		}

		public void ForceSetCurrentRoot(NestingLevelManager.NestingInfo nestingLevel)
		{
		}

		private void OnZoomOut()
		{
		}

		public bool CheckRootNestingCompleted()
		{
			return false;
		}

		public bool CheckCurrentNestingCompleted()
		{
			return false;
		}

		public bool CheckCurrentNestingCompleted(NestingLevelManager.NestingInfo nestingInfo)
		{
			return false;
		}

		private void SubscribeCollectableObjects(NestingLevelManager.NestingInfo currentLevel)
		{
		}

		private void UnscribeCollectableObjects(NestingLevelManager.NestingInfo currentLevel)
		{
		}

		private void OnObjectCollect(CollectableObject collectableObject)
		{
		}

		private bool CheckCurrentNestingAllObjectsPlaced(NestingLevelManager.NestingInfo nestingInfo)
		{
			return false;
		}
	}
}
