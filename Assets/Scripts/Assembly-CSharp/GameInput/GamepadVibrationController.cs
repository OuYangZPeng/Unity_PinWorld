using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common.Pool;
using Rewired;
using UnityCommon;

namespace GameInput
{
	public class GamepadVibrationController : IDisposable
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass9_0
		{
			public Joystick joystick;

			public GamepadVibrationController _003C_003E4__this;

			public VibrationPresetConfig.BaseVibrationSettings settings;

			public object channel;

			internal bool _003CVibrationCoroutine_003Eb__0(float progress)
			{
				return false;
			}
		}

		[CompilerGenerated]
		private sealed class _003CVibrationCoroutine_003Ed__9 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public GamepadVibrationController _003C_003E4__this;

			public VibrationPresetConfig vibrationPreset;

			private _003C_003Ec__DisplayClass9_0 _003C_003E8__1;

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
			public _003CVibrationCoroutine_003Ed__9(int _003C_003E1__state)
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

		private readonly ManualCoroutineRunner _manualCoroutineRunner;

		private readonly InputController _inputController;

		private bool _disposed;

		private readonly ObjectPool<object> _channelObjectPool;

		private readonly List<object> _usingChannels;

		public GamepadVibrationController(InputController inputController)
		{
		}

		public void Dispose()
		{
		}

		public void Update()
		{
		}

		public void StartVibration(VibrationPresetConfig vibrationPreset)
		{
		}

		[IteratorStateMachine(typeof(_003CVibrationCoroutine_003Ed__9))]
		private IEnumerator VibrationCoroutine(VibrationPresetConfig vibrationPreset)
		{
			return null;
		}

		public void StopAllCoroutines()
		{
		}
	}
}
