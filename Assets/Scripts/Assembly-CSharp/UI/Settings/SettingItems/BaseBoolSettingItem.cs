using Common.Data;
using UnityEngine;

namespace UI.Settings.SettingItems
{
	public abstract class BaseBoolSettingItem : BaseSettingItem
	{
		[SerializeField]
		private SettingSwitchView _view;

		private int _storedIndex;

		public override bool m_isModified => false;

		protected abstract Property<bool> m_property { get; }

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
