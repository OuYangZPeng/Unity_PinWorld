using System;
using System.Collections.Generic;
using Gameplay;
using Localization;
using UnityEngine;
using UnityEngine.Serialization;

namespace Configs
{
	[CreateAssetMenu(fileName = "BonusContentConfig", menuName = "Configs/BonusContentConfig", order = 0)]
	public class BonusContentConfig : ScriptableObject, IFontCharactersCollection
	{
		[Serializable]
		public class SoundtrackItemInfo
		{
			public string m_text;

			public BaseSoundSFX m_music;
		}

		[Serializable]
		public class CursorColorInfo
		{
			public CursorFramesConfig m_configForDisplayOnUI;
		}

		[Serializable]
		public class SkinInfo
		{
			public Color m_spriteColor;

			public Sprite m_skinSprite;

			public List<Material> m_materials;
		}

		public CursorColorInfo m_cursorColorInfo;

		public SkinInfo[] m_foxySkins;

		public SkinInfo[] m_benSkins;

		[FormerlySerializedAs("m_pack1Soundtracks")]
		public SoundtrackItemInfo[] m_bonusSoundtracks;

		public string GetUsedCharacters()
		{
			return null;
		}
	}
}
