using System.Collections.Generic;
using GameInput;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class DisplayResolutionSettingItem : BaseSettingItem
	{
		[SerializeField]
		private Button _applyButton;

		[SerializeField]
		private GameObject _gamepadButtonIcon;

		[SerializeField]
		private SettingSwitchView _view;

		private int _storedIndex;

		private readonly List<SettingSwitchView.IItemData> _resolutions;

		private readonly HashSet<Vector2Int> _resolutionsSet;

		private Resolution[] _screenResolutions;

		private float _timeToNextCheck;

		public override bool m_isModified => false;

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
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

		public override void OnValueManualUpdated()
		{
		}

		private void OnApplyClick()
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		public override void ResetToDefault()
		{
		}

		private void OnSelectedChanged(bool selected)
		{
		}

		private void OnInputTypeChanged(InputController.InputControllerType inputControllerType)
		{
		}

		private void UpdateGamepadButtonIconVisible()
		{
		}

		private void Update()
		{
		}

		private void CheckAndUpdateResolutions()
		{
		}

		private void RefreshResolutionList()
		{
		}

		private static bool AreSameResolutions(Resolution[] a, Resolution[] b)
		{
			return false;
		}
	}
}
