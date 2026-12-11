using System.Collections.Generic;
using Audio;
using Configs;
using UI.Settings;
using UI.Settings.SettingItems;
using UnityEngine;

namespace UI.HUD
{
	public class BonusContentPanelView : BaseBonusContentPanelView
	{
		private class MusicItemInfo
		{
			public BaseSoundSFX m_music;

			public SoundtrackMusicItem m_view;
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _levelMusic;
#endif

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _levelAmbient;
#endif

		[SerializeField]
		private SoundtrackMusicItem _etalonItem;

		[SerializeField]
		private Transform _itemsContainer;

		[SerializeField]
		private SetupSelectableNavigation _setupSelectableNavigation;

		[SerializeField]
		private BonusContentConfig _bonusContentConfig;

		[SerializeField]
		private float _delayBeforeRestoreVolume;

		[SerializeField]
		private GameObject _spaceBeforeMusicItem;

		private readonly List<MusicItemInfo> _musicItems;

		private int _currentPlayItemIndex;

#if PINWORLD_ENABLE_FMOD
		private BaseSoundSFX.EventInfo _currentPlayingEventInfo;
#endif

		private float? _initialLevelMusicVolume;

		private float? _initialLevelAmbientVolume;

		private bool _initialized;

		private bool _soundtrackUnlocked;

		private float _lastPlayTime;

		protected override void Awake()
		{
		}

		public void Init()
		{
		}

		private void AddItems(BonusContentConfig.SoundtrackItemInfo[] soundtracks)
		{
		}

		private static string GetMusicDuration(BaseSoundSFX sfx)
		{
			return null;
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		public void OnMusicItemClick(int index)
		{
		}

		public void OnMusicItemLeftPressed(int index)
		{
		}

		public void OnMusicItemRightPressed(int index)
		{
		}

		private void ScrollMusicTime(int offset)
		{
		}

		private void PlayMusic(int index)
		{
		}

		private void StopMusic(int currentPlayItemIndex)
		{
		}

		public bool UpdateContentUnlocked(bool soundtrackPackUnlocked)
		{
			return false;
		}

		private void LateUpdate()
		{
		}
	}
}
