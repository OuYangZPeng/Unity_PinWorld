using Common.Data;
using Utilities.Math;

namespace UI.Settings.SettingItems
{
	public class GamepadCameraSpeedSettingItem : BaseSliderSettingItem
	{
		private LogRangeConverter _logRangeConverter;

		protected override HandledProperty<float> m_propertyValue => null;

		protected override void OnInit()
		{
		}

		protected override float ToValue(float sliderValue)
		{
			return 0f;
		}

		protected override float ToSliderValue(float value)
		{
			return 0f;
		}
	}
}
