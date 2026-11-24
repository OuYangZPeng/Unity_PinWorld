using System.Collections.Generic;
using Configs;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class FoxySkinSettingItem : BaseIntArraySettingItem
	{
		[SerializeField]
		private BonusContentConfig _bonusContentConfig;

		[SerializeField]
		private Image _settingColorImage;

		[SerializeField]
		private Image _skinImage;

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

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnSkinChanged(int skinIndex)
		{
		}
	}
}
