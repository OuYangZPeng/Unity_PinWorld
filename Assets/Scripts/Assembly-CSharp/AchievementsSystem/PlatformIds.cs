using System;
using UnityEngine;

namespace AchievementsSystem
{
	[Serializable]
	public sealed class PlatformIds
	{
		[Tooltip("Steam achievement API name (e.g. ACH_FINISH_PROLOGUE)")]
		public string steam;

		public string gog;

		public string epic;

		public string playstation;

		public string nintendo;

		public string xbox;

		public string mac;
	}
}
