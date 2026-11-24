using System;
using System.Collections.Generic;

namespace AchievementsSystem
{
	[Serializable]
	public sealed class SaveSlotState
	{
		public string slotId;

		public Dictionary<string, AchievementState> byInternalId;

		public int radioMask;

		public int monkMask;
	}
}
