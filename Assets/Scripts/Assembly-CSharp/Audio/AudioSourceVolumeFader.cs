using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Audio
{
	public class AudioSourceVolumeFader : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CFadeCoroutine_003Ed__7 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AudioSourceVolumeFader _003C_003E4__this;

			public float targetVolume;

			private float _003CcurrentVolume_003E5__2;

			private float _003Ct_003E5__3;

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
			public _003CFadeCoroutine_003Ed__7(int _003C_003E1__state)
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
		private AudioSource _audioSource;

#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _fmodAudioSource;
#endif

		[Range(0f, 1f)]
		[SerializeField]
		private float _targetVolume;

		[Min(0.001f)]
		[SerializeField]
		private float _fadeDuration;

		[SerializeField]
		private AnimationCurve _curve;

		public void ActivateFade()
		{
		}

		public void ActivateFade(float targetVolume)
		{
		}

		[IteratorStateMachine(typeof(_003CFadeCoroutine_003Ed__7))]
		private IEnumerator FadeCoroutine(float targetVolume)
		{
			return null;
		}

		public void CancelFade()
		{
		}

		public void CompleteFader()
		{
		}
	}
}
