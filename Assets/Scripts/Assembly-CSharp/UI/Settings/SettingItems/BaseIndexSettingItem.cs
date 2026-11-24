using Common.Data;
using UnityEngine;

namespace UI.Settings.SettingItems
{
	public abstract class BaseIndexSettingItem : BaseSettingItem
	{
		[SerializeField]
		protected SettingSwitchView _view;

		private int _storedIndex;

		public override bool m_isModified => false;

		protected abstract HandledProperty<int> m_propertyValue { get; }

		protected override void OnInit()
		{
		}

		public override void OnLoad()
		{
		}

		public override void Store()
		{
		}

		public override void Apply()
		{
		}

		public override void Revert()
		{
		}

		private void OnViewIndexChanged(int index)
		{
		}

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}
	}
}
