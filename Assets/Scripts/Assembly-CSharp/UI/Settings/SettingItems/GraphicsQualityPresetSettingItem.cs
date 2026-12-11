using System;
using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public class GraphicsQualityPresetSettingItem : BaseIntArraySettingItem
	{
		public enum GraphicsQualityPreset
		{
			VeryLow = 0,
			Low = 1,
			Medium = 2,
			High = 3,
			VeryHigh = 4,
			Custom = 5
		}

		[Serializable]
		public class QualityPresetSettings
		{
			public enum Quality
			{
				Low = 0,
				Medium = 1,
				High = 2
			}

			public enum Antialiasing
			{
				Off = 0,
				X2 = 2,
				X4 = 4,
				X8 = 8
			}

			public enum WaterReflectionsQuality
			{
				Off = 0,
				Low = 1,
				Medium = 2,
				High = 3
			}

			public enum WaterQualityMode
			{
				Low = 1,
				Medium = 2,
				High = 3
			}

			public Quality m_shadowsQuality;

			public Antialiasing m_antialiasing;

			public WaterReflectionsQuality m_waterReflections;

			public bool m_waterInteractive;

			public WaterQualityMode m_waterQuality;

			public bool m_depthOfField;

			public bool m_cloudsShadows;
		}

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _veryLowText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _lowText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _mediumText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _highText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _veryHighText;
#endif

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _customText;
#endif

		[SerializeField]
		private QualityPresetSettings _veryLowSettings;

		[SerializeField]
		private QualityPresetSettings _lowSettings;

		[SerializeField]
		private QualityPresetSettings _mediumSettings;

		[SerializeField]
		private QualityPresetSettings _highSettings;

		[SerializeField]
		private QualityPresetSettings _veryHighSettings;

		[SerializeField]
		private ShadowsQualitySettingItem m_shadowsQualitySettingItem;

		[SerializeField]
		private AntialiasingSettingItem m_antialiasingSettingItem;

		[SerializeField]
		private WaterReflectionsSettingItem m_waterReflectionsSettingItem;

		[SerializeField]
		private WaterInteractiveSettingItem m_waterInteractiveSettingItem;

		[SerializeField]
		private WaterQualitySettingItem m_waterQualitySettingItem;

		[SerializeField]
		private DepthOfFieldSettingItem m_depthOfFieldSettingItem;

		[SerializeField]
		private CloudsShadowsSettingItem m_cloudsShadowsSettingItem;

		private QualityPresetSettings[] _presetSettings;

		private LocalGameSettings _gameSettings;

		private bool _inUpdatePropertyValue;

		private bool _inUpdateItem;

		protected QualityPresetSettings[] m_presetSettings => null;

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

		protected override void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnShadowsQualityChanged(int value)
		{
		}

		private void OnAntialiasingChanged(int value)
		{
		}

		private void OnWaterReflectionsChanged(int value)
		{
		}

		private void OnWaterInteractiveChanged(bool value)
		{
		}

		private void OnWaterQualityChanged(int value)
		{
		}

		private void OnDepthOfFieldChanged(bool value)
		{
		}

		private void OnCloudsShadowsChanged(bool value)
		{
		}

		private void UpdateCurrentQualityPreset()
		{
		}

		public GraphicsQualityPreset GetCurrentQualityPreset()
		{
			return GraphicsQualityPreset.VeryLow;
		}

		public void SetCurrentQualityPreset(int value)
		{
		}

		public override void Apply()
		{
		}

		public override void ResetToDefault()
		{
		}
	}
}
