using System.Collections.Generic;
using GameInput;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Objects
{
	[DisallowMultipleComponent]
	public abstract class BaseObjectAnimator : MonoBehaviour
	{
		[SerializeField]
		private CursorFramesConfig _customCursor;

		[SerializeField]
		private VibrationPresetConfig _tapVibrationPreset;

		[SerializeField]
		private BaseSoundSFX _audioSFX;

		[SerializeField]
		private bool _animateOnMouseHover;

		[SerializeField]
		private bool _animateOnMouseClick;

		public UnityEvent m_onPlacedAtStartEvent;

		public UnityEvent m_onPlaceEvent;

		public UnityEvent m_onHoverStartEvent;

		public UnityEvent m_onTapEvent;

		public UnityEvent m_onTapOrHoverEvent;

		protected NestingLevelManager _nestingLevelManager;

		protected static readonly HashSet<ObjectPart> OBJECT_PARTS_SET;

		protected int? _compoundLevel;

		protected ObjectPart _parentNestingObjectPart;

		public CursorFramesConfig m_customCursor => null;

		public abstract bool m_allPlaced { get; }

		public bool m_animateOnMouseHover
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public bool m_animateOnMouseClick
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void OnTap()
		{
		}

		public abstract void OnTap(Vector3 hitPos);

		public abstract void OnHoverStart();

		protected void StartTapVibration()
		{
		}

		protected void PlayTapSound(bool forceNormal)
		{
		}
	}
}
