using System.Collections.Generic;
using Subtitles;
using UnityEngine;

namespace Localization
{
	[CreateAssetMenu(fileName = "RepliqueListConfig", menuName = "Configs/Localization/RepliqueListConfig")]
	public class RepliqueListConfig : ScriptableObject
	{
		private class HeaderInfo
		{
			public bool m_skip;

			public string m_headerName;

			public bool m_isKey;

			public RepliqueList.Lang? m_lang;

			public string m_langStr;
		}

		public RepliqueList[] m_repliqueLists;

		public static void ReadCsv(string csvText, RepliqueList[] repliqueLists)
		{
		}

		private static RepliqueList.Lang? GetLangByTableColumnName(string tableColumnName)
		{
			return null;
		}

		public static bool CheckValidRepliqueLists(RepliqueList[] repliqueLists)
		{
			return false;
		}

		private static Dictionary<string, Replique> GetRepliqueDict(RepliqueList[] repliqueLists)
		{
			return null;
		}
	}
}
