using System.Collections.Generic;
using Configs;

namespace AchievementsSystem
{
	public class AchievementRadioGlobalHandler
	{
		public enum RadioName
		{
			Attic = 0,
			Backpack = 1,
			Lake = 2,
			Together = 3
		}

		private ProjectConfig _projectConfig;

		private readonly HashSet<RadioName> _radioNames;

		private bool _initialized;

		private int _platformProgress;

		private void Init()
		{
		}

		public void OnPlay(RadioName radioName)
		{
		}
	}
}
