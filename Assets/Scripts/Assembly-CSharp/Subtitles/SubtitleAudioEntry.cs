using System;
#if WOODO_ENABLE_FMOD
using FMODUnity;
#endif

namespace Subtitles
{
	[Serializable]
	public class SubtitleAudioEntry
	{
		public string m_voiceLanguage;

#if WOODO_ENABLE_FMOD
		public EventReference m_fmodAudio;
#endif
	}
}
