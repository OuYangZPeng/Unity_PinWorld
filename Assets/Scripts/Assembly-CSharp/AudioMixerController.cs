using System;
using Systems;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using FMODUnity;
#endif

public class AudioMixerController : IInitializable, IDisposable, ITickable
{
	public enum Snapshot
	{
		InGame = 0,
		InPause = 1
	}

	[Serializable]
	public class Settings
	{
		public string m_masterVCAName;

		public string m_soundVCAName;

		public string m_musicVCAName;

		public string m_voiceVCAName;

		public string m_ambientVCAName;

#if PINWORLD_ENABLE_FMOD
		public EventReference m_inGameSnapshot;
#endif

#if PINWORLD_ENABLE_FMOD
		public EventReference m_inPauseSnapshot;
#endif
	}

	private Settings _settings;

	private ApplicationCallbacks _applicationCallbacks;

	public readonly Message<Snapshot> m_onSnapshotChanged;

#if PINWORLD_ENABLE_FMOD
	private VCA _masterVCA;

	private VCA _voiceVCA;

	private VCA _musicVCA;

	private VCA _sfxVCA;

	private VCA _ambientVCA;
#endif

#if PINWORLD_ENABLE_FMOD
	private EventInstance _inGameSnapshotInstance;
#endif

#if PINWORLD_ENABLE_FMOD
	private EventInstance _inPauseSnapshotInstance;
#endif

#if PINWORLD_ENABLE_FMOD
	private EventInstance _currentSnapshot;
#endif

	private bool _snapshotsInitialized;

	private Snapshot _snapshot;

	private bool _isInitialized;

	private GameSettings _gameSettings;

	private float _currentVolumeByFocus;

	private float _targetVolumeByFocus;

	public Settings m_settings => null;

	public Snapshot m_snapshot => Snapshot.InGame;

	public void Initialize()
	{
	}

	private void Init()
	{
	}

	public void Dispose()
	{
	}

	private void OnApplicationFocus(bool focused)
	{
	}

	public void Tick()
	{
	}

	private void OnMasterVolumeChange(float volume)
	{
	}

	private void OnSoundVolumeChange(float volume)
	{
	}

	private void OnAmbientVolumeChange(float volume)
	{
	}

	private void OnMusicVolumeChange(float volume)
	{
	}

	private void OnVoiceVolumeChange(float volume)
	{
	}

	private void OnVoiceoverChange(bool voiceoverEnabled)
	{
	}

	public void SetSnapshot(Snapshot snapshot)
	{
	}

#if PINWORLD_ENABLE_FMOD
	private EventInstance GetSnapshotInstance(Snapshot snapshot)
	{
		return default;
	}
#endif
}
