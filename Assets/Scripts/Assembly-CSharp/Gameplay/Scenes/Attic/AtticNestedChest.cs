using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using UnityEngine;

namespace Gameplay.Scenes.Attic
{
	public class AtticNestedChest : MonoBehaviour
	{
		private enum OpenChestState
		{
			Closed = 0,
			FirstOpen = 1,
			Opened = 2
		}

		[CompilerGenerated]
		private sealed class _003CDelayedFirstOpenChest_003Ed__15 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public AtticNestedChest _003C_003E4__this;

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
			public _003CDelayedFirstOpenChest_003Ed__15(int _003C_003E1__state)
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
		private bool _forceAutoOpen;

		[SerializeField]
		private string _isUnlockedAnimatorParamName;

		[SerializeField]
		private float _delayBeforeFirstOpenChest;

		[SerializeField]
		private string _openChestStateSaveKey;

		[SerializeField]
		private Animator _keyAnimator;

		[SerializeField]
		private Animator _chestUpAnimator;

		private LevelProgressController _levelProgressController;

		private OpenChestState _currentOpenChestState;

		private Coroutine _delayedOpenChestCoroutine;

		private static readonly int IS_OPENED;

		private void Awake()
		{
		}

		private void OnDisable()
		{
		}

		public void OnAlreadyPlacedAllChestBaseObjects()
		{
		}

		public void OnPlacedAllChestBaseObjects()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedFirstOpenChest_003Ed__15))]
		private IEnumerator DelayedFirstOpenChest()
		{
			return null;
		}

		private void OpenChest()
		{
		}

		public void OnStartFirstOpenChestAnim()
		{
		}

		public void OnStartOpenChestAnim()
		{
		}

		public void OnStartCloseChestAnim()
		{
		}
	}
}
