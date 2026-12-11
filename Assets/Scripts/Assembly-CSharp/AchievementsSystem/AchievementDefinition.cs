using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.Serialization;

namespace AchievementsSystem
{
	[CreateAssetMenu(menuName = "Achievements/Achievement Definition", fileName = "Achievement_")]
	public sealed class AchievementDefinition : ScriptableObject
	{
		[FormerlySerializedAs("internalId")]
		[Header("Stable internal ID (never change after release)")]
		public string m_internalId;

		[FormerlySerializedAs("type")]
		public AchievementType m_type;

		[FormerlySerializedAs("maxProgress")]
		[Tooltip("For Progress achievements only. Binary ignores this.")]
		[SerializeField]
		private int _maxProgress;

		[FormerlySerializedAs("legacyInternalIds")]
		[Tooltip("Old internal IDs, for migration/remap if you renamed internalId by mistake.")]
		public string[] m_legacyInternalIds;

		[FormerlySerializedAs("platformIds")]
		[Header("Per-platform IDs")]
		public PlatformIds m_platformIds;

		[FormerlySerializedAs("steamStatName")]
		[Header("Steam (Steamworks.NET)")]
		[Tooltip("For Progress achievements: name of the INT stat used to store progress.")]
		public string m_steamStatName;

		public Sprite m_iconUnlocked;

		public Sprite m_iconLocked;

#if PINWORLD_ENABLE_LOCALIZATION
		public LocalizedString m_name;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		public LocalizedString m_description;
#endif

		public string m_nameFormat;

		public string m_descriptionFormat;

		public List<int> m_showAtProgressValues;

		public int m_maxProgress => 0;
	}
}
