using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using GameInput;
using UI.Settings;
using UnityEngine;
using UnityEngine.UI;

public class BrightnessSceneController : MonoBehaviour
{
	[CompilerGenerated]
	private sealed class _003CHideCoroutine_003Ed__13 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BrightnessSceneController _003C_003E4__this;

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
		public _003CHideCoroutine_003Ed__13(int _003C_003E1__state)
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
	private sealed class _003CShowCoroutine_003Ed__12 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		public BrightnessSceneController _003C_003E4__this;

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
		public _003CShowCoroutine_003Ed__12(int _003C_003E1__state)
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
	private sealed class _003CStart_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
	{
		private int _003C_003E1__state;

		private object _003C_003E2__current;

		private InputController _003CinputController_003E5__2;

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
		public _003CStart_003Ed__9(int _003C_003E1__state)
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

	[SerializeField]
	private DemoBuildSettings _demoBuildSettings;

	[SerializeField]
	private ProjectConfig _projectConfig;

	[SerializeField]
	private BrightnessScreenView _brightnessScreenView;

	[SerializeField]
	private Image _fadeImage;

	[Min(0.001f)]
	[SerializeField]
	private float _fadeShowDuration;

	[Min(0.001f)]
	[SerializeField]
	private float _fadeHideDuration;

	[SerializeField]
	private AnimationCurve _fadeShowCurve;

	[SerializeField]
	private AnimationCurve _fadeHideCurve;

	private void Awake()
	{
	}

	private IEnumerator Start()
	{
		PinWorldEntryFlow.Configure(_projectConfig, _demoBuildSettings);
		if (_fadeImage != null) _fadeImage.gameObject.SetActive(false);
		if (_brightnessScreenView == null) throw new InvalidOperationException("Missing brightness screen reference.");
		_brightnessScreenView.gameObject.SetActive(true);
		yield return null;
		// First brightness feedback frame is rendered before holding the single menu activation slot.
		PinWorldEntryFlow.PreloadMenu();
	}

	private void OnDestroy()
	{
	}

	private void OnBrightnessClose()
	{
	}

	[IteratorStateMachine(typeof(_003CShowCoroutine_003Ed__12))]
	private IEnumerator ShowCoroutine()
	{
		return null;
	}

	[IteratorStateMachine(typeof(_003CHideCoroutine_003Ed__13))]
	private IEnumerator HideCoroutine()
	{
		return null;
	}

	private void LoadNextScene()
	{
		PinWorldEntryFlow.OpenMenu();
	}
}
