namespace Localization
{
	public static class RuntimeLocaleUpdater
	{
		private const string TABLE_URL = "https://docs.google.com/spreadsheets/d/15NT7Vq-fVqPaxeoM-11ughF69sYDvaPn";

		private const string VOICEOVER = "https://docs.google.com/spreadsheets/d/15NT7Vq-fVqPaxeoM-11ughF69sYDvaPn/edit?gid=653158856#gid=653158856";

		private const string DIARY = "https://docs.google.com/spreadsheets/d/15NT7Vq-fVqPaxeoM-11ughF69sYDvaPn/edit?gid=581503123#gid=581503123";

		private const string UI = "https://docs.google.com/spreadsheets/d/15NT7Vq-fVqPaxeoM-11ughF69sYDvaPn/edit?gid=1960990747#gid=1960990747";

		private const string ACHIEVEMENTS = "https://docs.google.com/spreadsheets/d/15NT7Vq-fVqPaxeoM-11ughF69sYDvaPn/edit?gid=348568601#gid=348568601";

		private static string _CachedVoiceover;

		private static string _CachedDiary;

		private static string _CachedUI;

		private static string _CachedAchievements;

		private static RepliqueListConfig _RepliqueListConfig;

		public static void Load()
		{
		}

		public static void LoadOnlyRepliques()
		{
		}

		private static void ApplyChanges()
		{
		}

		private static void LoadRepliquesFromGoogle(ref string cachedText)
		{
		}

		private static bool LoadCsvFromGoogle(string tableUrl, ref string cachedText, out string result)
		{
			result = null;
			return false;
		}

		private static bool LoadCsvFromGoogle(string tableUrl, out string result)
		{
			result = null;
			return false;
		}

		private static void LoadTable(string tableUrl, string tableName, ref string cachedText)
		{
		}
	}
}
