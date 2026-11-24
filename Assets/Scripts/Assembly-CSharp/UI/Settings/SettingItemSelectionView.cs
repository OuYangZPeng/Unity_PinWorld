using LeTai.TrueShadow;
using UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace UI.Settings
{
	public class SettingItemSelectionView : ExtendedSelectable
	{
		public bool m_expandSnapHeight;

		[SerializeField]
		private Color _textNormalColor;

		[SerializeField]
		private Color _textHoverColor;

		[SerializeField]
		private Color _glowNormalColor;

		[SerializeField]
		private Color _glowHoverColor;

		[Min(0.0001f)]
		[SerializeField]
		private float _lerpSpeed;

		[SerializeField]
		private Graphic[] _graphics;

		[SerializeField]
		private Button[] _buttons;

		[SerializeField]
		private TrueShadow[] _glows;

		[SerializeField]
		private Button _pressableButton;

		public readonly Message m_onGamepadLeftPressed;

		public readonly Message m_onGamepadRightPressed;

		public readonly Message<bool> m_onGamepadActionPressed;

		public readonly Message<bool> m_onSelectedChanged;

		public readonly Message<SettingItemSelectionView, bool> m_onHoveredChanged;

		private EventSystem _eventSystem;

		private Transform _transform;

		private float _lerpValue;

		private bool _selected;

		private bool _hovered;

		private static int _lastRaycastFrame;

		private static RaycastResult _lastRaycastResult;

		public Color m_textNormalColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Color m_textHoverColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Color m_glowNormalColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public Color m_glowHoverColor
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public bool m_selected => false;

		public bool m_hovered
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		protected override void Awake()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void Update()
		{
		}

		protected virtual void OnLeftPressed()
		{
		}

		protected virtual void OnRightPressed()
		{
		}

		protected virtual void OnActionPressed(bool firstFramePressed)
		{
		}

		private void SetLerpValue(float value)
		{
		}

		private static RaycastResult GetObjectUnderMouse(EventSystem eventSystem)
		{
			return default;
		}

		public override void OnSelect(BaseEventData eventData)
		{
		}

		public override void OnDeselect(BaseEventData eventData)
		{
		}
	}
}
