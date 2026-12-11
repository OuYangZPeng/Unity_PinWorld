using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Rendering;

namespace UI.Map
{
	public class MapNightTransitionView : MonoBehaviour
	{
		[SerializeField]
		private PlayableDirector _playableDirector;

		[SerializeField]
		private BaseSoundSFX _sfx;

#if PINWORLD_ENABLE_URP_RENDERGRAPH
		[SerializeField]
		private Volume _volume;
#endif

		private bool _started;

		private void Awake()
		{
		}

		public void Play()
		{
		}

		public void PlaySFX()
		{
		}

		public void OnTimelineCompleted()
		{
		}
	}
}
