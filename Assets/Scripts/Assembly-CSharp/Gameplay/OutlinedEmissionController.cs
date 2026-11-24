using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay
{
	public class OutlinedEmissionController : MonoBehaviour
	{
		[CompilerGenerated]
		private sealed class _003CSetColorCoroutine_003Ed__21 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public OutlinedEmissionController _003C_003E4__this;

			public Color color;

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
			public _003CSetColorCoroutine_003Ed__21(int _003C_003E1__state)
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
		private Material _outlinedMaterial;

		[ColorUsage(false, true)]
		[SerializeField]
		private Color _defaultEmissionColor;

		[ColorUsage(false, true)]
		[SerializeField]
		private Color _maxEmissionColor;

		[SerializeField]
		private AnimationCurve _emissionCurve;

		private BaseObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private Color? _storedColor;

		private Color _currentColor;

		private Coroutine _colorCoroutine;

		private NestingOutlinedEmissionSettings _nestingOutlinedEmissionSettings;

		private static readonly int EMISSION_COLOR;

		private void Awake()
		{
		}

		private void Start()
		{
		}

		private void UpdateNestingOutlineEmissionSettings()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart part)
		{
		}

		private void OnLevelSwitch(NestingObject nestingObject, NestingLevelManager.NestingInfo currentNesting)
		{
		}

		private void UpdateEmission(bool immediateUpdate)
		{
		}

		public void ForceUpdateImmediate()
		{
		}

		[IteratorStateMachine(typeof(_003CSetColorCoroutine_003Ed__21))]
		private IEnumerator SetColorCoroutine(Color color, float duration)
		{
			return null;
		}

		private void SetColor(Color color)
		{
		}
	}
}
