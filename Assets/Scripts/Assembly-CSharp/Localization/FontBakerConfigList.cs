using UnityEngine;

namespace Localization
{
	[CreateAssetMenu(fileName = "FontBakerConfigList", menuName = "Configs/Localization/FontBakerConfigList", order = 0)]
	public class FontBakerConfigList : ScriptableObject
	{
		public bool m_useAssetTableCollection;

		public ScriptableObject m_fontsAssetCollection;

		public FontBakerConfig[] m_allFontBakerConfigs;

		public bool m_useFontBakerConfigs;

		public FontBakerConfig[] _fontBakerConfigs;
	}
}
