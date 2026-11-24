using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackSwitchToChestHandler : MonoBehaviour
	{
		[SerializeField]
		private NestingObject _rootChestNesting;

		[SerializeField]
		private NestingObject _lastChestNesting;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnHandleBeforeSwitch(NestingObject targetNestingObject, LevelSwitcher.SwitchLevelHandleOptions handleOptions)
		{
		}
	}
}
