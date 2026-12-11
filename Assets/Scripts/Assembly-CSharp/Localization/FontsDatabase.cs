using System;
using System.Collections.Generic;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace Localization
{
	[CreateAssetMenu(fileName = "FontsDatabase", menuName = "Settings/FontsDatabase", order = 0)]
	public class FontsDatabase : ScriptableObject
	{
		[Serializable]
		private class Entry
		{
			public string m_key;

			public long m_keyId;

			public List<LocalizedFontInfo> m_fonts;

			public Entry(string key, long keyId)
			{
			}
		}

		[Serializable]
		private class LocalizedFontInfo
		{
			public string m_lang;

			public FontInfo m_fontInfo;

			public LocalizedFontInfo(string lang, FontInfo fontInfo)
			{
			}
		}

		[SerializeField]
		private List<Entry> _entries;

		private readonly Dictionary<string, Dictionary<string, FontInfo>> _cache;

		private readonly Dictionary<long, Dictionary<string, FontInfo>> _idCache;

		private static FontsDatabase _Instance;

		public static FontsDatabase m_Instance => null;

		private void OnEnable()
		{
		}

#if PINWORLD_ENABLE_LOCALIZATION
		public FontInfo GetFontInfo(string key, Locale locale)
		{
			return null;
		}
#endif

		public FontInfo GetFontInfo(string key, string lang)
		{
			return null;
		}

#if PINWORLD_ENABLE_LOCALIZATION
		public FontInfo GetFontInfo(long key, Locale locale)
		{
			return null;
		}
#endif

		public FontInfo GetFontInfo(long key, string lang)
		{
			return null;
		}

		private void RebuildCache()
		{
		}
	}
}
