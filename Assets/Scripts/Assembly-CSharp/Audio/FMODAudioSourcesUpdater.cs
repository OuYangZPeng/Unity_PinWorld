#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
using UnityEngine;

namespace Audio
{
	public class FMODAudioSourcesUpdater : MonoBehaviour
	{
		private static FMODAudioSourcesUpdater _Instance;

		private FMOD.Studio.System _studioSystem;

		public static bool m_initialized { get; set; }

		public static void Initialize()
		{
		}

		private void Update()
		{
		}
	}
}
#endif
