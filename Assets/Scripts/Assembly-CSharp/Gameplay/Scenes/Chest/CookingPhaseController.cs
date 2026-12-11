using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using AOT;
using Audio;
#if PINWORLD_ENABLE_FMOD
using FMOD;
#endif
#if PINWORLD_ENABLE_FMOD
using FMOD.Studio;
#endif
#if PINWORLD_ENABLE_FMOD
using EventInstance = FMOD.Studio.EventInstance;
#endif
using UnityEngine;

namespace Gameplay.Scenes.Chest
{
	public class CookingPhaseController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public CookingPhaseController _003C_003E4__this;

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
			public _003CStart_003Ed__14(int _003C_003E1__state)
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

		public readonly Message<int> m_onPhaseTick;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _musicSource;
#endif

		[Min(0.0001f)]
		[SerializeField]
		private float _beatsPerMinute;

#if PINWORLD_ENABLE_FMOD
		private EventInstance _eventInstance;
#endif

#if PINWORLD_ENABLE_FMOD
		private EVENT_CALLBACK _beatCallback;
#endif

		private bool _callbackAdded;

		private int _beatCount;

		private double _timelineLength;

		private double _nextTickTime;

		private double _timelinePos;

		private int _prevEventPos;

		private double _beatsInterval;

		private float _waitForFMOD;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__14))]
		private IEnumerator Start()
		{
			return null;
		}

#if PINWORLD_ENABLE_FMOD
		[MonoPInvokeCallback(typeof(EVENT_CALLBACK))]
		private RESULT BeatEventCallback(EVENT_CALLBACK_TYPE type, IntPtr instancePtr, IntPtr parameterPtr)
		{
			return RESULT.OK;
		}
#endif

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void ScrollToEnd()
		{
		}
	}
}
