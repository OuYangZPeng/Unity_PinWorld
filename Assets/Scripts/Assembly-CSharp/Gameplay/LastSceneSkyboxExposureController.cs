using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay
{
	public class LastSceneSkyboxExposureController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CSetExposureCoroutine_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LastSceneSkyboxExposureController _003C_003E4__this;

			public float value;

			public float duration;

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
			public _003CSetExposureCoroutine_003Ed__17(int _003C_003E1__state)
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
		private Material _material;

		[SerializeField]
		private float _defaultExposure;

		[SerializeField]
		private float _maxExposure;

		[SerializeField]
		private AnimationCurve _exposureCurve;

		private BaseObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private NestingLevelManager _levelManager;

		private float? _storedValue;

		private float _currentValue;

		private Coroutine _coroutine;

		private static readonly int EXPOSURE;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart part)
		{
		}

		private void UpdateExposure(bool immediateUpdate)
		{
		}

		public void ForceUpdateImmediate()
		{
		}

		[IteratorStateMachine(typeof(_003CSetExposureCoroutine_003Ed__17))]
		private IEnumerator SetExposureCoroutine(float value, float duration)
		{
			return null;
		}

		private void SetExposure(float value)
		{
		}
	}
}
