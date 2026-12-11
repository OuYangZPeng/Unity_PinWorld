using System;
using Configs;
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
using UnityEngine;
using UnityEngine.UI;

namespace UI.Diary
{
	public class DiaryChapterTabButtonView : MonoBehaviour
	{
		public enum State
		{
			Hidden = 0,
			VisibleNormal = 1,
			VisibleActive = 2
		}

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Button _button;

		[SerializeField]
		private Image _image;

		[SerializeField]
		private Image _icon;

		[SerializeField]
		private float _lockedPosYOffset;

		[SerializeField]
		private UnityEngine.Sprite _lockedSprite;

		[SerializeField]
		private Vector2 _transitionTimescale;

		[SerializeField]
		private int _chapterIndex;

		[SerializeField]
		private BaseSoundSFX _sfxShow;

		[SerializeField]
		private BaseSoundSFX _sfxHide;

		[SerializeField]
		private BaseSoundSFX _sfxClick;

		[SerializeField]
		private string _sfxChapterIndexParameter;

		[NonSerialized]
		public bool m_deactivated;

		private DemoBuildSettings _demoBuildSettings;

		private static readonly int STATE;

		private static readonly int TRANSITION_TIMESCALE;

		private State _state;

		private bool _locked;

		private UnityEngine.Sprite _imageSprite;

		private Vector2 _anchorMin;

		private Vector2 _anchorMax;

		private RectTransform _imageRectTransform;

#if PINWORLD_ENABLE_FMOD
		private PARAMETER_ID? _sfxChapterIndexParameterId;
#endif

		public Button m_button => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void SetState(State state)
		{
		}

		private void UpdateState()
		{
		}

		public void SetLocked(bool locked)
		{
		}

		private void StoreAnchors()
		{
		}

		public void OnChapterTabShow()
		{
		}

		public void OnChapterTabHide()
		{
		}

		public void PlayClickSFX()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void PrepareClickSFX(BaseSoundSFX.EventInfo eventInfo)
		{
		}
#endif
	}
}
