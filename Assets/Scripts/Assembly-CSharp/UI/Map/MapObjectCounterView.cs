using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Configs;
using TMPro;
using UnityEngine;

namespace UI.Map
{
	public class MapObjectCounterView : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003C_003Ec__DisplayClass14_0
		{
			public int startValue;

			public int targetValue;

			public int prevTextValue;

			public MapObjectCounterView _003C_003E4__this;

			public float prevSfxTime;

			internal void _003CCounterProcess_003Eb__0(float progress)
			{
			}
		}

		[CompilerGenerated]
		private sealed class _003CCounterProcess_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public MapObjectCounterView _003C_003E4__this;

			private _003C_003Ec__DisplayClass14_0 _003C_003E8__1;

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
			public _003CCounterProcess_003Ed__14(int _003C_003E1__state)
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
		private bool _disableInDemo;

		[SerializeField]
		private TextMeshProUGUI _countLabel;

		[SerializeField]
		private float _maxDuration;

		[Min(0.01f)]
		[SerializeField]
		private float _countPerSecond;

		[SerializeField]
		private BaseSoundSFX _counterSFX;

		[SerializeField]
		private float _minSFXInterval;

		[SerializeField]
		private float _delayBeforeAnim;

		private ProgressManager _progressManager;

		private DemoBuildSettings _demoBuildSettings;

		private const string PREV_VALUE_KEY = "MAP_PREV_OBJECT_COUNTER_VALUE";

		private bool _needActivateOnStart;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		public void ActivateAnim()
		{
		}

		[IteratorStateMachine(typeof(_003CCounterProcess_003Ed__14))]
		private IEnumerator CounterProcess()
		{
			return null;
		}
	}
}
