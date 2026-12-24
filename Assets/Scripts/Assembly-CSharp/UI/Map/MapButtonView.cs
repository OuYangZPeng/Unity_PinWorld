using GameInput;
using Gameplay.Scenes;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace UI.Map
{
	public class MapButtonView : MonoBehaviour
	{
		public enum AnimState
		{
			BlackDot = 0,
			Icon = 1,
			Play = 2,
			PlayPressed = 4
		}

		[SerializeField]
		private UnityEvent onPlayClickEvent;

		[SerializeField]
		private VibrationPresetConfig _vibrationOnStartLevel;

		[SerializeField]
		private Image _progressImage;

		[SerializeField]
		private GameObject _choosedFX;

		[SerializeField]
		private Button _button;

		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private MapDOFPoint _mapDofPoint;

		[SerializeField]
		private Transform _depthOnlyObject;

		[Range(60f, 80f)]
		[SerializeField]
		private float _pointDepth;

		[SerializeField]
		private GameLevelInfo _gameLevelInfo;

		[SerializeField]
		private bool _selectOnHover;

		[SerializeField]
		private MapButtonTooltipView _selectionTooltip;

		private MapView _mapView;

		private ProgressManager _progressManager;

		private bool _isPointerOver;

		private AnimState _animState;

		private Camera _camera;

		private Canvas _canvas;

		private static readonly int ANIM_STATE;

		private static readonly int FLY_CYCLE_OFFSET;

		private bool _choosedFXActive;

		private float _selectedTime;

		public Button m_button => null;

		public MapDOFPoint mapDofPoint => null;

		public bool m_selectOnHover
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public GameLevelInfo m_gameLevelInfo => _gameLevelInfo;

		public MapButtonTooltipView m_selectionTooltip => null;

		public AnimState m_animState => AnimState.BlackDot;

		private void Awake()
		{
		}

		public void SetAnimState(AnimState state)
		{
		}

		public void SetProgress(float progress)
		{
		}

		public void OnClick()
		{
		}

		public void SetChoosedFXEnabled(bool value)
		{
		}

		public void SetCamera(Camera cam)
		{
		}

		private void UpdateDepthObjectPos()
		{
		}

		private void Update()
		{
		}

		public void OnPointerEnter()
		{
		}

		public void OnPointerExit()
		{
		}
	}
}
