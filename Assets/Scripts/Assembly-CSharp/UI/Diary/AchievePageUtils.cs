using System;
using AchievementsSystem;

namespace UI.Diary
{
	public class AchievePageUtils
	{
		[Serializable]
		public abstract class BaseAchievementItemInfo
		{
			public AchievementIconView m_icon;

			public AchievementDefinition m_achievementDefinition;

			public LocalizeTextMeshProSimpleFormat m_title;

			public LocalizeTextMeshProSimpleFormat m_description;
		}

		public static void ApplyFormat(BaseAchievementItemInfo itemInfo)
		{
		}

		public static void ApplyFormat(AchievementDefinition definition, LocalizeTextMeshProSimpleFormat title, LocalizeTextMeshProSimpleFormat description)
		{
		}
	}
}
