using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class FrameRateLimitSettingItem : BaseSettingItem
	{
		[SerializeField]
		private SettingSwitchView _view;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _noLimitText;
#endif

		private static readonly int[] _LimitValues;

		private int _storedIndex;

		private readonly List<SettingSwitchView.IItemData> _values;

		public override bool m_isModified => false;

		protected override void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		public override void OnManualDestroy()
		{
		}

		private void Unscribe()
		{
		}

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

		private void OnVSyncChanged(int value)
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
