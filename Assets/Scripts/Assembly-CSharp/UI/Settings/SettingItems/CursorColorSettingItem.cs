using System.Collections.Generic;
using Configs;
using UnityEngine;

namespace UI.Settings.SettingItems
{
	public class CursorColorSettingItem : BaseIntArraySettingItem
	{
		[SerializeField]
		private BonusContentConfig _bonusContentConfig;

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
