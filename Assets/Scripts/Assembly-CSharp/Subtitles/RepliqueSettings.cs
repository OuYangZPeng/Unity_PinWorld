using UnityEngine;
using UnityEngine.Serialization;

namespace Subtitles
{
	[CreateAssetMenu(fileName = "RepliqueSettings", menuName = "Configs/RepliqueSettings", order = 0)]
	public class RepliqueSettings : ScriptableObject
	{
		[Tooltip("Delay after complete replique and before fade")]
		public float m_additionalAudioDuration;

		public float m_minimumAdditionalAudioDuration;

		[FormerlySerializedAs("m_characterDuration")]
		public float m_backFadeInDuration;

		public float m_fadeDuration;

		public float m_switchPageFadeDuration;

		[Min(1f)]
		public int m_pageLineCount;

		[Min(0f)]
		public float m_characterDuration;
	}
}
