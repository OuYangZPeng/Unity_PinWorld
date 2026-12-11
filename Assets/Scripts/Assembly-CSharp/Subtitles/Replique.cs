using System;
using System.Collections.Generic;
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif
using UnityEngine;
using UnityEngine.Serialization;

namespace Subtitles
{
	[Serializable]
	public class Replique : ISerializationCallbackReceiver
	{
		public enum AlignMode
		{
			OffsetFromStart = 0,
			OffsetFromEnd = 1,
			Percent = 2
		}

		public bool m_enabled;

		public string m_guid;

		public string m_id;

		public float m_additionalDuration;

		[FormerlySerializedAs("m_text")]
		public string m_textRu;

		public string m_textEn;

		[FormerlySerializedAs("m_textJp")]
		public string m_textJa;

		public string m_textEs;

		public string m_textDe;

		public string m_textZh;

		public string m_textZhHant;

		public string m_textFr;

		public string m_textKo;

		public string m_textTh;

		public string m_textEsMx;

		public string m_textPtBr;

		public string m_textIt;

		public string m_textPl;

		public string m_textTr;

		public string m_textCs;

		public string m_textHu;

		public string m_textNl;

		public string m_textUk;

		public List<SubtitleTimingEntry> m_subtitleTimings;

		[FormerlySerializedAs("m_timings")]
		public SubtitleTimings m_timingsEnEn;

		public SubtitleTimings m_timingsRuEn;

		[FormerlySerializedAs("m_timingsJpEn")]
		public SubtitleTimings m_timingsJaEn;

		public SubtitleTimings m_timingsEsEn;

		public SubtitleTimings m_timingsDeEn;

		public SubtitleTimings m_timingsZhEn;

		public SubtitleTimings m_timingsZhHantEn;

		public SubtitleTimings m_timingsFrEn;

		public SubtitleTimings m_timingsKoEn;

		public SubtitleTimings m_timingsThEn;

		public SubtitleTimings m_timingsEsMxEn;

		public SubtitleTimings m_timingsPtBrEn;

		public SubtitleTimings m_timingsItEn;

		public SubtitleTimings m_timingsPlEn;

		public SubtitleTimings m_timingsTrEn;

		public SubtitleTimings m_timingsCsEn;

		public SubtitleTimings m_timingsHuEn;

		public SubtitleTimings m_timingsNlEn;

		public SubtitleTimings m_timingsUkEn;

#if PINWORLD_ENABLE_FMOD
		[FormerlySerializedAs("m_audio")]
		public EventReference m_fmodAudioEn;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioFr;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioDe;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioRu;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioKo;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioEs;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioJa;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_fmodAudioZh;
#endif

		public bool m_isLastRepliqueInGroup;

		public int m_repliqueGroupIndex;

		public Color m_color;

		[SerializeField]
		private int m_needObjects;

		public float m_position;

		public AlignMode m_alignMode;

		private Dictionary<(string textLang, string voiceLang), SubtitleTimings> _timingsByLanguagePair;

		public Replique(string guid)
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}

		private void ConvertTimings()
		{
		}

		public void RebuildTimingsCache()
		{
		}

		public bool TryGetTimings(string textLanguage, string voiceLanguage, out SubtitleTimings timings)
		{
			timings = null;
			return false;
		}

		public int GetNeedObjectsCount(int totalStoryObjectsCount)
		{
			return 0;
		}

		public void SetFromIndexFromStart(int targetNeedObjectsCount, int totalStoryObjectsCount)
		{
		}

		public void ChangeAlignMode(AlignMode alignMode, int totalStoryObjectsCount)
		{
		}

		public string GetTextByLang(RepliqueList.Lang lang, bool rawValue)
		{
			return null;
		}

		public string GetTextByLang(string lang, bool rawValue)
		{
			return null;
		}

		public void SetTextByLang(string lang, string value)
		{
		}

		public SubtitleTimings GetTimingsByLang(RepliqueList.Lang textLang, string voiceLang, bool createIfNotExists)
		{
			return null;
		}

		public SubtitleTimings GetTimingsByLang(string textLangStr, string voiceLangStr, bool createIfNotExists)
		{
			return null;
		}

#if PINWORLD_ENABLE_FMOD
		public EventReference GetAudioByLang(string voiceLang)
		{
			return default;
		}
#endif

		public static string GetTextPropertyNameByLang(RepliqueList.Lang lang)
		{
			return null;
		}

		public static string GetVoicePropertyNameByLang(string voiceLang)
		{
			return null;
		}

		public static int GetWordCount(string str)
		{
			return 0;
		}

		public static bool GetWordInfo(string str, int wordNum, out int wordStartIndex, out int wordEndIndex)
		{
			wordStartIndex = default;
			wordEndIndex = default;
			return false;
		}
	}
}
