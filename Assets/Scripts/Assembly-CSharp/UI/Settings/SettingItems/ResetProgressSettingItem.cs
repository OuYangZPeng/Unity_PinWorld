using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public class ResetProgressSettingItem : BaseSettingItem
	{
		[SerializeField]
		private Button _applyButton;

		[SerializeField]
		private Image _fillImage;

		[SerializeField]
		private ResetProgressPopupView _resetProgressPopupView;

		[Min(0.001f)]
		[SerializeField]
		private float _unfillDuration;

		[Min(0.001f)]
		[SerializeField]
		private float _holdDuration;

		[SerializeField]
		private AnimationCurve _fillCurve;

		private ProgressManager _progressManager;

		private float _holdTime;

		private int _lastPressedFrame;

		private bool _pressEnabled;

		public override bool m_isModified => false;

		protected override void OnEnable()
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

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}

		private void OnApplyClick()
		{
		}

		protected override void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		private void Update()
		{
		}
	}
}
