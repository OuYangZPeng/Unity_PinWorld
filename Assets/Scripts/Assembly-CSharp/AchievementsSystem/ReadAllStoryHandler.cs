using UI.Diary;
using UnityEngine;

namespace AchievementsSystem
{
	public class ReadAllStoryHandler : MonoBehaviour
	{
		[SerializeField]
		private AchievementDefinition _achievementDefinition;

		[SerializeField]
		private DiaryScreenView _diaryScreenView;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnLorPageIndexChanged(int lorPageIndex)
		{
		}
	}
}
