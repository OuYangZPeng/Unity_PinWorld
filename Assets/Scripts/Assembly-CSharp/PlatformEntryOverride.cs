#if PINWORLD_ENABLE_LOCALIZATION
using System;
using UnityEngine.Localization;
using UnityEngine.Localization.Metadata;
using UnityEngine.Localization.Tables;

[Serializable]
[Metadata(AllowedTypes = (MetadataType.AllTableEntries | MetadataType.AllSharedTableEntries))]
public class PlatformEntryOverride : IEntryOverride, IMetadata
{
	public LocalizedString m_switch;

	public LocalizedString m_xbox;

	public LocalizedString m_ps;

	public EntryOverrideType GetOverride(out TableReference tableReference, out TableEntryReference tableEntryReference)
	{
		tableReference = default;
		tableEntryReference = default;
		return EntryOverrideType.None;
	}
}
#endif
