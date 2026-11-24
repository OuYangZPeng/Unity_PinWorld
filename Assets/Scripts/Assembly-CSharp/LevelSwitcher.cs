using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Data;
using Gameplay;
using UI;
using UI.HUD;
using UnityEngine;
using UnityEngine.UI;

public class LevelSwitcher : MonoBehaviour
{
	public class SwitchLevelHandleOptions
	{
		public bool m_forceHandleCustom;

		public NestingObject m_overrideTargetNesting;

		public bool m_cancelSwitch;
	}

	public class BeforeFadeHandleOptions
	{
		public bool m_cancelSwitch;
	}

	[CompilerGenerated]
	private sealed class _003CBackToUp_003Ed__33 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelSwitcher _003C_003E4__this;

		public bool canTogglePause;

		private NestingObject _003CtargetNestingObject_003E5__2;

		private bool _003CisCompleted_003E5__3;

		private NestingLevelManager.NestingInfo _003CnestingInfo_003E5__4;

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
		public _003CBackToUp_003Ed__33(int _003C_003E1__state)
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
	private sealed class _003CFadeInImage_003Ed__34 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelSwitcher _003C_003E4__this;

		private Color _003Cc_003E5__2;

		private float _003Ct_003E5__3;

		private float _003Cduration_003E5__4;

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
		public _003CFadeInImage_003Ed__34(int _003C_003E1__state)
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
	private sealed class _003CFadeOutImage_003Ed__35 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelSwitcher _003C_003E4__this;

		private Color _003Cc_003E5__2;

		private float _003Ct_003E5__3;

		private float _003Cduration_003E5__4;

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
		public _003CFadeOutImage_003Ed__35(int _003C_003E1__state)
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
	private sealed class _003CSwitchLevel_003Ed__31 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public LevelSwitcher _003C_003E4__this;

		public NestingObject nestingObject;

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
		public _003CSwitchLevel_003Ed__31(int _003C_003E1__state)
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

	public readonly Message<NestingObject, BeforeFadeHandleOptions> m_onHandleBeforeFade;

	public readonly Message<ObjectPart, NestingLevelManager.NestingInfo> m_onBeforeLevelSwitch;

	public readonly Message<NestingObject, NestingLevelManager.NestingInfo> m_onLevelSwitched;

	public readonly Message<SwitchLevelHandleOptions> m_onHandleBeforeFadeSwitchUp;

	public readonly Message<NestingObject, SwitchLevelHandleOptions> m_onHandleBeforeSwitch;

	public readonly Message<SwitchLevelHandleOptions> m_onHandleBeforeSwitchUp;

	public readonly Message<bool, NestingObject, NestingLevelManager.NestingInfo> m_onLevelSwitchedUp;

	public readonly SingleChannelValueBoolAnd m_enableSwitchFromNesting;

	public readonly SingleChannelValueBoolAnd m_canEnterNesting;

	public Image m_fadeImage;

	public AnimationCurve m_fadeInCurve;

	public AnimationCurve m_fadeOutCurve;

	public float m_delayBeforeSwitchToBack;

	private ObjectsPanel _objectsPanel;

	private LevelCompleteHandler _levelCompleteHandler;

	private BaseLevelObjectsLoader _levelObjectsLoader;

	private NestingLevelManager _levelManager;

	private ObjectSelection _objectSelection;

	private PauseStateController _pauseStateController;

	private ObjectPartPlaceHandler _objectPartPlaceHandler;

	private TakeObjectScreenView _takeObjectScreenView;

	private ActiveScreenController _activeScreenController;

	private bool _levelSwitching;

	private Coroutine _backToUpCoroutine;

	public bool m_isLevelSwitching => false;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void ManualSwitchLevel(NestingObject nestingObject)
	{
	}

	[IteratorStateMachine(typeof(_003CSwitchLevel_003Ed__31))]
	private IEnumerator SwitchLevel(NestingObject nestingObject)
	{
		return null;
	}

	public void BackToUpLevel(bool canTogglePause)
	{
	}

	[IteratorStateMachine(typeof(_003CBackToUp_003Ed__33))]
	private IEnumerator BackToUp(bool canTogglePause)
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFadeInImage_003Ed__34))]
	private IEnumerator FadeInImage()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CFadeOutImage_003Ed__35))]
	private IEnumerator FadeOutImage()
	{
		return null;
	}

	private void Update()
	{
	}

	private bool CanBackToUpLevel()
	{
		return false;
	}

	private bool CanTogglePause()
	{
		return false;
	}
}
