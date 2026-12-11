using System;
using System.Collections.Generic;
using Audio;
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class MusicProgressController : MonoBehaviour
	{
		[Serializable]
		public class ProgressInfo
		{
			public int m_paramValue;

			public RepliqueReference m_replique;
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private string _paramName;

		[SerializeField]
		private List<ProgressInfo> _repliques;

		private SubtitlesController _subtitlesController;

		private LevelProgressController _levelProgressController;

		private int _currentProgress;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnMusicPlay(FMODAudioSource audioSource)
		{
		}
#endif

		private void UpdateMusicProgress()
		{
		}

		private void OnPlayReplique(Replique replique)
		{
		}

		public void SetCurrentProgress(int newProgress)
		{
		}
	}
}
