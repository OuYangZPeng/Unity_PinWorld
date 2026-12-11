using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class VSyncSettingItem : BaseIntArraySettingItem
	{
#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _vsyncOff;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _vsyncDoubleBuffered;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _vsyncTripleBuffered;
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
