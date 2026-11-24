using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

[DisallowMultipleComponent]
public class SpriteSelectable : MonoBehaviour, IPointerDownHandler, IEventSystemHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler, ISelectHandler, IDeselectHandler
{
	internal static class SetPropertyUtility
	{
		public static bool SetColor(ref Color currentValue, Color newValue)
		{
			return false;
		}

		public static bool SetStruct<T>(ref T currentValue, T newValue) where T : struct
		{
			return false;
		}

		public static bool SetClass<T>(ref T currentValue, T newValue) where T : class
		{
			return false;
		}
	}

	public enum Transition
	{
		None = 0,
		ColorTint = 1,
		SpriteSwap = 2,
		Animation = 3
	}

	protected enum SelectionState
	{
		Normal = 0,
		Highlighted = 1,
		Pressed = 2,
		Selected = 3,
		Disabled = 4
	}

	[StructLayout((LayoutKind)3)]
	[CompilerGenerated]
	private struct _003C_003Ec__DisplayClass44_0
	{
		public bool useRGB;

		public Color currentColor;

		public Color targetColor;

		public bool useAlpha;
	}

	[CompilerGenerated]
	private sealed class _003CCrossFadeColor_003Ed__43 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public SpriteSelectable _003C_003E4__this;

		public Color targetColor;

		public float duration;

		public bool ignoreTimeScale;

		public bool useAlpha;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCrossFadeColor_003Ed__43(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	[CompilerGenerated]
	private sealed class _003CCrossFadeColor_003Ed__44 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public bool useRGB;

		public Color targetColor;

		public bool useAlpha;

		public SpriteSelectable _003C_003E4__this;

		public bool ignoreTimeScale;

		public float duration;

		private _003C_003Ec__DisplayClass44_0 _003C_003E8__1;

		private float _003Ct_003E5__2;

		object IEnumerator<object>.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		object IEnumerator.Current
		{
			[DebuggerHidden]
			get
			{
				return null;
			}
		}

		[DebuggerHidden]
		public _003CCrossFadeColor_003Ed__44(int _003C_003E1__state)
		{
		}

		[DebuggerHidden]
		void IDisposable.Dispose()
		{
		}

		private bool MoveNext()
		{
			return false;
		}

		bool IEnumerator.MoveNext()
		{
			//ILSpy generated this explicit interface implementation from .override directive in MoveNext
			return this.MoveNext();
		}

		[DebuggerHidden]
		void IEnumerator.Reset()
		{
		}
	}

	private bool _enableCalled;

	[FormerlySerializedAs("transition")]
	[SerializeField]
	private Transition m_Transition;

	[FormerlySerializedAs("colors")]
	[SerializeField]
	private ColorBlock m_Colors;

	[FormerlySerializedAs("spriteState")]
	[SerializeField]
	private SpriteState m_SpriteState;

	[FormerlySerializedAs("animationTriggers")]
	[SerializeField]
	private AnimationTriggers m_AnimationTriggers;

	[Tooltip("Can the Selectable be interacted with?")]
	[SerializeField]
	private bool m_Interactable;

	[FormerlySerializedAs("highlightGraphic")]
	[FormerlySerializedAs("m_HighlightGraphic")]
	[SerializeField]
	private SpriteRenderer m_TargetGraphic;

	private Coroutine _fadeCoroutine;

	private bool _isPointerInside;

	private bool _isPointerDown;

	private bool _hasSelection;

	public Transition m_transition
	{
		get
		{
			return Transition.None;
		}
		set
		{
		}
	}

	public ColorBlock m_colors
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public SpriteState m_spriteState
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public AnimationTriggers m_animationTriggers
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public SpriteRenderer m_spriteRenderer
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public bool m_interactable
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	protected SelectionState m_currentSelectionState => SelectionState.Normal;

	protected SpriteSelectable()
	{
	}

	protected virtual void Awake()
	{
	}

	protected bool IsInteractable()
	{
		return false;
	}

	protected virtual void OnEnable()
	{
	}

	private void OnSetProperty()
	{
	}

	protected virtual void OnDisable()
	{
	}

	protected void InstantClearState()
	{
	}

	protected void DoStateTransition(SelectionState state, bool instant)
	{
	}

	private void StartColorTween(Color targetColor, bool instant)
	{
	}

	[IteratorStateMachine(typeof(_003CCrossFadeColor_003Ed__43))]
	public IEnumerator CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CCrossFadeColor_003Ed__44))]
	public IEnumerator CrossFadeColor(Color targetColor, float duration, bool ignoreTimeScale, bool useAlpha, bool useRGB)
	{
		return null;
	}

	private void DoSpriteSwap(Sprite newSprite)
	{
	}

	private void TriggerAnimation(string triggername)
	{
	}

	protected bool IsHighlighted()
	{
		return false;
	}

	protected bool IsPressed()
	{
		return false;
	}

	private void EvaluateAndTransitionToSelectionState()
	{
	}

	public virtual void OnPointerDown(PointerEventData eventData)
	{
	}

	public virtual void OnPointerUp(PointerEventData eventData)
	{
	}

	public virtual void OnPointerEnter(PointerEventData eventData)
	{
	}

	public virtual void OnPointerExit(PointerEventData eventData)
	{
	}

	public virtual void OnSelect(BaseEventData eventData)
	{
	}

	public virtual void OnDeselect(BaseEventData eventData)
	{
	}
}
