using System.Collections.Generic;
using Audio;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using Subtitles;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackMusicProgressController : MonoBehaviour
	{
		public enum MusicProgress
		{
			Start = 0,
			Mouse = 1,
			Mouse_Comp = 2,
			Shoe = 3,
			Shoe_Comp = 4,
			Mouse_Shoe_Comp = 5
		}

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		[SerializeField]
		private NestingObject _mouseNesting;

		[SerializeField]
		private NestingObject _shoeNesting;

		[SerializeField]
		private List<NestingObject> _monksNestings;

		[SerializeField]
		private BaseSoundSFX _openMonk1SFX;

		[SerializeField]
		private BaseSoundSFX _openMonk2SFX;

		[SerializeField]
		private BaseSoundSFX _openMonk3SFX;

		[SerializeField]
		private BaseSoundSFX _openMonk4SFX;

		[SerializeField]
		private RepliqueReference _enableSongAfterThisReplique;

		[Header("Voice Pan(Left/Right)")]
		[SerializeField]
		private string _panParameterName;

		[SerializeField]
		private float _panMoveSpeed;

		[SerializeField]
		private float _panMaxSpeed;

		[SerializeField]
		private float _panSmoothTime;

		[SerializeField]
		private bool _opposidePanRandom;

		[SerializeField]
		private Vector2 _oppositeRandomMinMax;

		private LevelProgressController _levelProgressController;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private LevelCompleteHandler _levelCompleteHandler;

		private SubtitlesController _subtitlesController;

		private MusicProgress _currentStartValue;

		private MusicProgress _currentProgress;

		private bool _mouseCompleted;

		private bool _shoeCompleted;

		private int _visibleMonksCount;

#if PINWORLD_ENABLE_FMOD
		private PARAMETER_ID? _panParameterId;
#endif

		private float _panValue;

		private float _targetPanValue;

		private float _panVelocity;

		private bool _singingEnabled;

		private void Awake()
		{
		}

		private void UpdateCurrentStartValue()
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

		private void OnPlayReplique(Replique replique)
		{
		}

		private void UpdateMusicProgress()
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnNestingLevelCompleted()
		{
		}

		private void Update()
		{
		}
	}
}
