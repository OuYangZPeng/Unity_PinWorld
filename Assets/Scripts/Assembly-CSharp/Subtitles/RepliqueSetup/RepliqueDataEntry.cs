using System;

namespace Subtitles.RepliqueSetup
{
	[Serializable]
	public class RepliqueDataEntry
	{
		public string m_repliqueConfigName;

		public string m_repliqueGuid;

		public string m_id;

		public string m_textLang;

		public string m_voiceLang;

		public SubtitleTimings m_timings;
	}
}
