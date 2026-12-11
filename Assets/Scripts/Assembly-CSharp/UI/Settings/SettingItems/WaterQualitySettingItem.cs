using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class WaterQualitySettingItem : BaseIntArraySettingItem
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _veryLowQualityText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _lowQualityText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _mediumQualityText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _highQualityText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _veryHighQualityText;
#endif

		protected override int m_propertyValue
		{
			get
			{
				return 0;
			}
			set
			{
			}
		}

		protected override void FillItems(List<SettingSwitchView.IItemData> items)
		{
		}

		public override void ResetToDefault()
		{
		}
	}
}
