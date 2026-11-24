using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Components;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	[RequireComponent(typeof(Image))]
	public class MapWheel2dAnimation : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CStart_003Ed__10 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MapWheel2dAnimation _003C_003E4__this;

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
			public _003CStart_003Ed__10(int _003C_003E1__state)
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
		private Image _image;

		[SerializeField]
		private RotateObject _wheel3dRotateObject;

		[Range(0f, 1f)]
		[SerializeField]
		private float _cycleOffset;

		[SerializeField]
		private float _animSpeed;

		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private AnimationCurve _alphaCurve;

		[SerializeField]
		private float _alphaAnimDelay;

		[SerializeField]
		private float _alphaAnimDuration;

		[SerializeField]
		private UnityEngine.Sprite[] _frames;

		private void Awake()
		{
		}

		[IteratorStateMachine(typeof(_003CStart_003Ed__10))]
		private IEnumerator Start()
		{
			return null;
		}

		private void Update()
		{
		}
	}
}
