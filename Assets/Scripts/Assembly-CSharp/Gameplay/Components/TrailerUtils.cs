using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Playables;

namespace Gameplay.Components
{
	public class TrailerUtils : MonoBehaviour
	{
		public enum CursorMode
		{
			None = 0,
			ForceEnabled = 1,
			ForceDisabled = 2
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__18 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public TrailerUtils _003C_003E4__this;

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
			public _003CStart_003Ed__18(int _003C_003E1__state)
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

		public Camera m_customReflectionCamera;

		public CursorMode m_cursorMode;

		public bool m_disableAllCanvases;

		public bool m_unloadHUD;

		public bool m_disableMSAA;

		public PlayableDirector m_timeline1;

		public float m_initialTime1;

		public PlayableDirector m_timeline2;

		public float m_initialTime2;

		public GameObject[] m_activateOnAwake;

		public string[] m_deactivateByName;

		public UnityEvent m_onAwake;

		public UnityEvent m_onStart;

		public UnityEvent m_onEnable;

		public GameObject[] m_bounceObjects;

		public PlacingSettings m_bouncePlaceSettings;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__18))]
		private IEnumerator Start()
		{
			return null;
		}

		private void DisableAllCanvases()
		{
		}

		private void DeactivateByName()
		{
		}

		public void PlayTimeline1()
		{
		}

		public void PlayTimeline2()
		{
		}

		public void StartRecording()
		{
		}

		public void StopRecording()
		{
		}

		public void StartBounce()
		{
		}
	}
}
