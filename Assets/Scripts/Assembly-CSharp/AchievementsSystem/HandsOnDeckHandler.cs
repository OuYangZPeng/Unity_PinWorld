using Gameplay.Scenes;
using UnityEngine;

namespace AchievementsSystem
{
	public class HandsOnDeckHandler : MonoBehaviour
	{
		[SerializeField]
		private AchievementDefinition _achievementDefinition;

		[SerializeField]
		private ShipFishKissHandler _shipFishKissHandler;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnSyncHandle()
		{
		}
	}
}
