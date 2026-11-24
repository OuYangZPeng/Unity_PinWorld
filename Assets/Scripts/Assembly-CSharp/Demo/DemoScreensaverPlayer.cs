using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using GameInput;
using UnityEngine;

namespace Demo
{
	public class DemoScreensaverPlayer : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CDelayedDestroyVideoInstance_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public DemoScreensaverPlayer _003C_003E4__this;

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
			public _003CDelayedDestroyVideoInstance_003Ed__18(int _003C_003E1__state)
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
		private DemoVideoPlayerView _videoPlayerPrefab;

		private DemoBuildSettings _demoBuildSettings;

		private ProgressManager _progressManager;

		private ProjectConfig _projectConfig;

		private float _nextShowVideoTime;

		private bool _videoShowed;

		private InputController _inputController;

		private DemoVideoPlayerView _videoInstance;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnControllerChanged()
		{
		}

		private void Update()
		{
		}

		private void OnAnyChanged()
		{
		}

		private float GetTrailerDelayTime()
		{
			return 0f;
		}

		private void ShowVideo()
		{
		}

		private void HideVideo()
		{
		}

		private void DestroyVideoInstance()
		{
		}

		private void OnDemoResetGameFadeCompleted()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedDestroyVideoInstance_003Ed__18))]
		private IEnumerator DelayedDestroyVideoInstance()
		{
			return null;
		}
	}
}
