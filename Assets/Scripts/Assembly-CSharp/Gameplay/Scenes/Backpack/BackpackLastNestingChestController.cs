using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackLastNestingChestController : MonoBehaviour
	{
		[SerializeField]
		private CollectableObject _collectableObject;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private ObjectsPanel _objectsPanel;

		private BaseLevelObjectsLoader _levelObjectsLoader;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLastObjectCollected(CollectableObject obj)
		{
		}

		private void OnHandleBeforeSwitchUp(LevelSwitcher.SwitchLevelHandleOptions handleOptions)
		{
		}

		private void SwitchToUp()
		{
		}
	}
}
