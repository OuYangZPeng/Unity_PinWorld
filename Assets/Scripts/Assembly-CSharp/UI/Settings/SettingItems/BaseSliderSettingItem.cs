using Common.Data;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings.SettingItems
{
	public abstract class BaseSliderSettingItem : BaseSettingItem
	{
		[SerializeField]
		private SettingsScreenConfig _settingsConfig;

		[SerializeField]
		private Slider _slider;

		[SerializeField]
		private float _minValue;

		[SerializeField]
		private float _maxValue;

		[SerializeField]
		private int _sliderMaxValue;

		private float _storedValue;

		public float m_minValue => 0f;

		public float m_maxValue => 0f;

		public float m_sliderMaxValue => 0f;

		public override bool m_isModified => false;

		protected abstract HandledProperty<float> m_propertyValue { get; }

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

		protected override void OnGamepadLeftPressed()
		{
		}

		protected override void OnGamepadRightPressed()
		{
		}

		public void StepMinus()
		{
		}

		public void StepPlus()
		{
		}

		private void OnSliderChanged(float value)
		{
		}

		protected virtual float ToValue(float sliderValue)
		{
			return 0f;
		}

		protected virtual float ToSliderValue(float value)
		{
			return 0f;
		}

		public override void OnValueManualUpdated()
		{
		}

		public override void ResetToDefault()
		{
		}
	}
}
