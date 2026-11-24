using System.Collections.Generic;
using UnityEngine;
#if WOODO_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class ColorBlindModeSettingItem : BaseIntArraySettingItem
	{
#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _offText;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _protanopiaText;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _deuteranopiaText;
#endif

#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _tritanopiaText;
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
