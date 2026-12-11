using System;
using Configs;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif

namespace Audio
{
	public class MenuAmbientSoundController : IInitializable, IDisposable
	{

		private ProjectConfig _settings;

		private AudioMixerController _audioMixerController;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnSnapshotChanged(AudioMixerController.Snapshot snapshot)
		{
		}
	}
}
