using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Components
{
	public class PlayAnimations : MonoBehaviour
	{
		public enum SortType
		{
			None = 0,
			Random = 1,
			FromCenter = 2,
			ToCenter = 3,
			FromCamera = 4,
			ToCamera = 5
		}

		private class ObjectsComparerByPos : IComparer<BaseObjectAnimator>
		{
			private readonly Vector3 _pos;

			private readonly bool _inversed;

			public ObjectsComparerByPos(Vector3 pos, bool inversed)
			{
			}

			public int Compare(BaseObjectAnimator x, BaseObjectAnimator y)
			{
				return 0;
			}
		}

		[CompilerGenerated]
		private sealed class _003CPlayAnimationsWithDelay_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public PlayAnimations _003C_003E4__this;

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
			public _003CPlayAnimationsWithDelay_003Ed__15(int _003C_003E1__state)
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

		public bool m_playAtOnce;

		public float m_startInterval;

		public Transform m_root;

		public SortType m_sortType;

		public BaseObjectHighlighter m_playOnStartHighlight;

		public BaseObjectAnimator[] m_ignoreObjects;

		public bool m_ignoreDoorObjects;

		private readonly List<BaseObjectAnimator> _animatedObjects;

		private Vector3? _waveCenter;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnPlayHighlight(Vector3? waveCenter)
		{
		}

		public void StartAnimations()
		{
		}

		private void GetAllAnimatedObjects()
		{
		}

		[IteratorStateMachine(typeof(_003CPlayAnimationsWithDelay_003Ed__15))]
		private IEnumerator PlayAnimationsWithDelay()
		{
			return null;
		}

		private int ComparisonRandom(BaseObjectAnimator x, BaseObjectAnimator y)
		{
			return 0;
		}

		private void Update()
		{
		}
	}
}
