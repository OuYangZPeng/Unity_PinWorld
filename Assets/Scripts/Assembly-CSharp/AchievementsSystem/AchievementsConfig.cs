using UnityEngine;

namespace AchievementsSystem
{
	[CreateAssetMenu(menuName = "Achievements/Achievements Config", fileName = "AchievementsConfig")]
	public sealed class AchievementsConfig : ScriptableObject
	{
		public AchievementDefinition[] definitions;

		public AchievementDefinition chestCompleted;

		public AchievementDefinition roomCompleted;

		public AchievementDefinition villageCompleted;

		public AchievementDefinition benCompleted;

		public AchievementDefinition fightCompleted;

		public AchievementDefinition lakeCompleted;

		public AchievementDefinition takeLastBackpack;

		public AchievementDefinition afterStars;

		public AchievementDefinition readEveryStory;

		public AchievementDefinition placePieces1;

		public AchievementDefinition placePieces2;

		public AchievementDefinition placePieces3;

		public AchievementDefinition firstPhoto;

		public AchievementDefinition replayAnyLevel;

		public AchievementDefinition unpackIt;

		public AchievementDefinition petCharacters;

		public AchievementDefinition lightItUp;

		public AchievementDefinition walkieTalkie;

		public AchievementDefinition findMonks;

		public AchievementDefinition handsOnDeck;

		public AchievementDefinition photoStraw;

		public AchievementDefinition photoBee;

		public AchievementDefinition photoFireplace;

		public AchievementDefinition photoCaptain;

		[Header("Merge behavior")]
		[Tooltip("If true, on init we will push local progress/unlocks to platform when platform is behind.")]
		public bool pushLocalToPlatformIfNeeded;

		[Tooltip("If true, platform overwrites local (not recommended with per-slot progress).")]
		public bool platformIsStrictTruth;

		[Tooltip("Schema version for local state (for migrations).")]
		public int localStateSchemaVersion;
	}
}
