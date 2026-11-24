using System;
using System.Collections.Generic;

namespace AchievementsSystem
{
	[Serializable]
	public sealed class LocalAchievementsFile
	{
		public int schemaVersion;

		public string gameBuild;

		public List<SaveSlotState> slots;
	}
}
