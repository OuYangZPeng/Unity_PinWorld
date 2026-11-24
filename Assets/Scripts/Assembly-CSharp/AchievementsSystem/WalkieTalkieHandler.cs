using Gameplay.Objects;
using UnityEngine;

namespace AchievementsSystem
{
	public class WalkieTalkieHandler : MonoBehaviour
	{
		[SerializeField]
		private AchievementRadioGlobalHandler.RadioName _radioName;

		[SerializeField]
		private WalkieTalkieSFXPlayer _walkieTalkieSFXPlayer;

		private AchievementRadioGlobalHandler _achievementRadioGlobalHandler;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAllVoicesPlayed()
		{
		}
	}
}
