using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Animations;
using UnityEngine;

namespace Gameplay.Objects
{
	public class WalkieTalkieSFXPlayer : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedStop_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float duration;

			public WalkieTalkieSFXPlayer _003C_003E4__this;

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
			public _003CDelayedStop_003Ed__21(int _003C_003E1__state)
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
		private Renderer _renderer;

		[SerializeField]
		private int _lightMaterialIndex;

		[SerializeField]
		private Material _activeLightMaterial;

		[SerializeField]
		private SimpleAnimation _simpleAnimation;

		[SerializeField]
		private BaseSoundSFX[] _sounds;

		[SerializeField]
		private int _voiceCount;

		public readonly Message<int> m_onPlay;

		public readonly Message<int> m_onStop;

		public readonly Message m_onAllVoicesPlayed;

#if PINWORLD_ENABLE_FMOD
		private BaseSoundSFX.EventInfo _currentEventInfo;
#endif

		private int _currentIndex;

		private readonly List<Material> _materials;

		private Material _inactiveLightMaterial;

		private bool _isLightActive;

		private bool _isPlaying;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAnimStarted()
		{
		}

		private void OnDisable()
		{
		}

		public void ForcePlayNext()
		{
		}

		public void PlayIfNotPlaying()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedStop_003Ed__21))]
		private IEnumerator DelayedStop(float duration)
		{
			return null;
		}

		private void SetLightActive(bool active)
		{
		}

		private bool IsPlaying()
		{
			return false;
		}

		private void Stop()
		{
		}
	}
}
