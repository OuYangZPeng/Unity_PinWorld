using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.Rendering;

namespace Lightmapping
{
	[ExecuteInEditMode]
	public class EnvironmentLightingController : MonoBehaviour
	{
		[Serializable]
		public class Settings
		{
			public Material m_customSkybox;

			public AmbientMode m_ambientMode;

			[Range(0f, 8f)]
			public float m_ambientIntensity;

			[ColorUsage(false, true)]
			public Color m_skyColor;

			[ColorUsage(false, true)]
			public Color m_equatorColor;

			[ColorUsage(false, true)]
			public Color m_groundColor;
		}

		[CompilerGenerated]
		private sealed class _003CStart_003Ed__5 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public EnvironmentLightingController _003C_003E4__this;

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
			public _003CStart_003Ed__5(int _003C_003E1__state)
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

		[HideInInspector]
		[SerializeField]
		private bool _initialized;

		[SerializeField]
		private Settings _editModeSettings;

		[SerializeField]
		private Settings _playModeSettings;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__5))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Init()
		{
		}

		private void InitSettings(Settings settings)
		{
		}

		private void Apply(Settings settings)
		{
		}
	}
}
