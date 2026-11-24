using AchievementsSystem;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class StarsMonkView : MonoBehaviour
	{
		[SerializeField]
		private AchievementMonksGlobalHandler.MonkName _monkName;

		private bool _collected;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAchievementsInitialized()
		{
		}
	}
}
