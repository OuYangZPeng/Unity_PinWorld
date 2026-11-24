using System.Collections.Generic;
using UnityEngine;
#if WOODO_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class AntialiasingSettingItem : BaseIntArraySettingItem
	{
#if WOODO_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _disabledText;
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
