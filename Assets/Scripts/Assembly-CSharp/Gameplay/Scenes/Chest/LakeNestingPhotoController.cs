using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Systems;
using Gameplay.Animations;
using Gameplay.Objects;
using UnityCommon;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes.Chest
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class LakeNestingPhotoController : MonoBehaviour, ISerializationCallbackReceiver, IPrebakeHandler
#else
	public class LakeNestingPhotoController : MonoBehaviour, ISerializationCallbackReceiver
#endif
	{
		[CompilerGenerated]
		private sealed class _003CDelayedAddLastPhotoToPanel_003Ed__14 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeNestingPhotoController _003C_003E4__this;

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
			public _003CDelayedAddLastPhotoToPanel_003Ed__14(int _003C_003E1__state)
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
		private sealed class _003CDelayedPlayFallAnimations_003Ed__17 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeNestingPhotoController _003C_003E4__this;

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
			public _003CDelayedPlayFallAnimations_003Ed__17(int _003C_003E1__state)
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
		private sealed class _003CDelayedPlayLastPhotoFallAnimation_003Ed__19 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeNestingPhotoController _003C_003E4__this;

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
			public _003CDelayedPlayLastPhotoFallAnimation_003Ed__19(int _003C_003E1__state)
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
		private Transform _fallingThingsContainer;

		[SerializeField]
		private ObjectPartAddToPanel _objectsAddToPanel;

		[SerializeField]
		private SimpleAnimation[] _fallingSimpleAnimations;

		[SerializeField]
		private Transform _lastPhotoFallContainer;

		[SerializeField]
		private ObjectPart _lastPhoto;

		[SerializeField]
		private SimpleAnimation _lastPhotoFallAnimation;

		[Disable]
		[SerializeField]
		private OriginalObjectRef<LakeNestingPhotoController>.Type m_originalObject;

		private bool _objectsAnimationsPlayed;

		private bool _lastPhotoAnimationPlayed;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private void Awake()
		{
		}

		public void OnPhotoObjectsAlreadyPlaced()
		{
		}

		public void OnPhotoObjectsPlaced()
		{
		}

		public void OnPreLastPhotoObjectsAlreadyPlaced()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedAddLastPhotoToPanel_003Ed__14))]
		private IEnumerator DelayedAddLastPhotoToPanel()
		{
			return null;
		}

		public void OnPreLastPhotoObjectsPlaced()
		{
		}

		private void PlayFallAnimations()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedPlayFallAnimations_003Ed__17))]
		private IEnumerator DelayedPlayFallAnimations()
		{
			return null;
		}

		private void PlayLastPhotoFallAnimation()
		{
		}

		[IteratorStateMachine(typeof(_003CDelayedPlayLastPhotoFallAnimation_003Ed__19))]
		private IEnumerator DelayedPlayLastPhotoFallAnimation()
		{
			return null;
		}

		private bool IsValidNesting()
		{
			return false;
		}

		private void Update()
		{
		}

		public void OnPrebake()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
