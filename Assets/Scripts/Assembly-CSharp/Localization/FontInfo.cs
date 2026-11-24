using TMPro;
using UnityEngine;

namespace Localization
{
	[CreateAssetMenu(fileName = "FontInfo", menuName = "Configs/Localization/FontInfo", order = 0)]
	public class FontInfo : ScriptableObject
	{
		public readonly Message m_onFontChanged;

		public TMP_FontAsset m_fontAsset;

		public Material m_materialPreset;
	}
}
