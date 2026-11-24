using System;
using System.Collections.Generic;

namespace Subtitles.RepliqueSetup
{
	[Serializable]
	public class RepliqueTimingsData
	{
		public List<RepliqueDataEntry> m_dataEntries;

		public void AddData(string textLang, string voiceLang, string configName, string repliqueGuid, string id, SubtitleTimings subtitleTimings)
		{
		}

		public string ConvertToJson()
		{
			return null;
		}

		public void ImportFromJson(string json)
		{
		}
	}
}
