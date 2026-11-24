using System.Collections.Generic;

namespace AchievementsSystem
{
	public sealed class PlatformAchievementSnapshot
	{
		public readonly Dictionary<string, AchievementState> byInternalId;

		public bool TryGet(string internalId, out AchievementState state)
		{
			state = null;
			return false;
		}

		public void Set(string internalId, bool unlocked, int progress)
		{
		}
	}
}
