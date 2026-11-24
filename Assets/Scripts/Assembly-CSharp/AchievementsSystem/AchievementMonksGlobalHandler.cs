using System.Collections.Generic;
using Configs;

namespace AchievementsSystem
{
	public class AchievementMonksGlobalHandler
	{
		public enum MonkName
		{
			Room = 0,
			Village = 1,
			Attic = 2,
			Ben = 3,
			Backpack = 4,
			Ship = 5,
			LakeDay = 6,
			LakeNight = 7,
			Together = 8,
			LastScene = 9,
			Count = 10
		}

		private ProjectConfig _projectConfig;

		private readonly HashSet<MonkName> _monkNames;

		private bool _initialized;

		private int _platformProgress;

		private void Init()
		{
		}

		public void OnCollect(MonkName monkName)
		{
		}
	}
}
