using System.Collections.Generic;
using AchievementsSystem;
using UnityEngine;

namespace UI.SideNotification
{
	public class AchievementNotificationController : MonoBehaviour
	{
		public class AchievementInfo
		{
			public readonly AchievementDefinition m_definition;

			public readonly int m_currentProgress;

			public readonly int m_maxProgress;

			public AchievementInfo(AchievementDefinition definition, int currentProgress, int maxProgress)
			{
			}
		}

		[SerializeField]
		private AchievementNotificationView _achievementNotificationView;

		[SerializeField]
		private AchievementDefinition _testAchievementDefinition;

		private ActiveScreenController _activeScreenController;

		private ProgressManager _progressManager;

		private readonly Queue<AchievementInfo> _achievementDefinitionsQueue;

		private Coroutine _showNotificationCoroutine;

		private float _timeToShow;

		private AchievementInfo _currentAchievementInfo;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnUnlockAchievement(Achievements.AchievementInfo info)
		{
		}

		public void Show(AchievementDefinition achievementDefinition, int currentProgress, int maxProgress)
		{
		}

		private void Update()
		{
		}
	}
}
