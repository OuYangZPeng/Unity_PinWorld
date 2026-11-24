using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Coffee.UISoftMask;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	public class MaskLerpController : MonoBehaviour
	{
		[Serializable]
		public class MaskInfo
		{
			public Texture2D mask;

			public List<BaseMapMaskAlphaCurve> grayscaledImages;

			public List<Behaviour> components;
		}

		public enum DownSamplingRate
		{
			None = 0,
			x1 = 1,
			x2 = 2,
			x4 = 4,
			x8 = 8
		}

		[CompilerGenerated]
		private sealed class _003CDelayedUpdateMask_003Ed__27 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MaskLerpController _003C_003E4__this;

			public CustomRenderTexture rt;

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
			public _003CDelayedUpdateMask_003Ed__27(int _003C_003E1__state)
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
		private RawImage _rawImage;

		[SerializeField]
		private SoftMask _softMask;

		[SerializeField]
		private MaskInfo[] _maskInfos;

		[Range(0f, 1f)]
		[SerializeField]
		private float _progress;

		[SerializeField]
		private DownSamplingRate _downSamplingRate;

		[SerializeField]
		private CustomRenderTexture _renderTexture;

		[SerializeField]
		private Material _material;

		private bool _hasChanged;

		private int _prevIndex;

		private Material _materialInstance;

		private static readonly int MASK_TEX0;

		private static readonly int MASK_TEX1;

		private static readonly int LERP_VALUE;

		public CustomRenderTexture renderTexture => null;

		private void OnEnable()
		{
		}

		protected void OnDisable()
		{
		}

		private void OnValidate()
		{
		}

		public void SetProgress(float progress01)
		{
		}

		private void Update()
		{
		}

		public void ForceUpdate()
		{
		}

		private void UpdateProgress()
		{
		}

		private int GetCurrentProgressIndex(out int nextIndexInt, out float progressToNext)
		{
			nextIndexInt = default;
			progressToNext = default;
			return 0;
		}

		private void SetImagesAlpha(MaskInfo maskInfo, float alpha)
		{
		}

		private void ActivateAnimators(MaskInfo maskInfo, bool active)
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedUpdateMask_003Ed__27))]
		private IEnumerator DelayedUpdateMask(CustomRenderTexture rt)
		{
			return null;
		}

		private void GetDownSamplingSize(DownSamplingRate rate, out int w, out int h)
		{
			w = default;
			h = default;
		}

		private void OnCurrentProgressIndexDrawInspector()
		{
		}
	}
}
