using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay.Objects
{
	public class ObjectFader : MonoBehaviour
	{
		private class MaterialInfo
		{
			public readonly Material m_material;

			public readonly int m_cutoffPropertyId;

			public MaterialInfo(Material material, int cutoffPropertyId)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CFadeInCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public float delay;

			public ObjectFader _003C_003E4__this;

			private float _003Ct_003E5__2;

			private float _003CwaitTime_003E5__3;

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
			public _003CFadeInCoroutine_003Ed__17(int _003C_003E1__state)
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
		private sealed class _003CFadeOutCoroutine_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public ObjectFader _003C_003E4__this;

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
			public _003CFadeOutCoroutine_003Ed__21(int _003C_003E1__state)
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

		private readonly List<MaterialInfo> _materials;

		private readonly Dictionary<Renderer, Material[]> _materialsMap;

		private readonly List<Collider> _colliders;

		[SerializeField]
		private ObjectFaderConfig _config;

		private Renderer[] _renderers;

		private bool _faded;

		private static readonly int FADER_CUTOFF;

		private static readonly int CUTOFF;

		public bool m_faded => false;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		public void FadeIn(float delay = 0f)
		{
		}

		public void FadeOut()
		{
		}

		public void FadeOutImmidiate()
		{
		}

		private void FadeInImmediate()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeInCoroutine_003Ed__17))]
		private IEnumerator FadeInCoroutine(float delay)
		{
			return null;
		}

		private void PrepareForFadeIn()
		{
		}

		private void EnableColliders()
		{
		}

		private void DisableColliders()
		{
		}

		[IteratorStateMachine(typeof(_003CFadeOutCoroutine_003Ed__21))]
		private IEnumerator FadeOutCoroutine()
		{
			return null;
		}

		private void CopyMaterials()
		{
		}

		private void ClearMaterials()
		{
		}
	}
}
