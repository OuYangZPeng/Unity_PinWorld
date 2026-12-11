using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Systems;
using Common;
using Gameplay.Objects;
using UnityCommon;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes.Chest
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class LakeNestingBoatController : MonoBehaviour, ISerializationCallbackReceiver, IPrebakeHandler
#else
	public class LakeNestingBoatController : MonoBehaviour, ISerializationCallbackReceiver
#endif
	{
		[Serializable]
		public class ClonesGroupInfo
		{
			public List<ObjectPart> m_clones;
		}

		[CompilerGenerated]
		private sealed class _003CShowObject_003Ed__20 : IEnumerator<object>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private object _003C_003E2__current;

			public LakeNestingBoatController _003C_003E4__this;

			public GameObject go;

			private HintObject _003ChintObject_003E5__2;

			private float _003CdestroyTime_003E5__3;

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
			public _003CShowObject_003Ed__20(int _003C_003E1__state)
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
		private CompoundObjectsEventsHandler _groundedObjects;

		[SerializeField]
		private List<ClonesGroupInfo> _swimmingGroups;

		[SerializeField]
		private float _showDuration;

		[SerializeField]
		private AnimationCurve _showCurve;

		[SerializeField]
		private HintConfig _showObjectBlinkHintConfig;

		[SerializeField]
		private float _showObjectBlinkDestroyDelay;

		[Disable]
		[SerializeField]
		private OriginalObjectRef<LakeNestingBoatController>.Type m_originalObject;

		private NestingLevelManager _nestingLevelManager;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private HintSystem _hintSystem;

		private readonly LinkedList<ObjectPart> _fishesLinkedList;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private readonly ManualCoroutineRunner _coroutineRunner;

		private readonly List<HintObject> _showHintObjects;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void Update()
		{
		}

		private void OnClonePlaced(ObjectPart objectPart, bool withSounds)
		{
		}

		private void ShowGroundedObjects()
		{
		}

		[IteratorStateMachine(typeof(_003CShowObject_003Ed__20))]
		private IEnumerator ShowObject(GameObject go)
		{
			return null;
		}

		private void OnBeforeObjectPlace(ObjectPart objectPart)
		{
		}

		private void OnHintStateChanged(HintSystem.State prevState, HintSystem.State newState)
		{
		}

		private void ClearShowHintObjects()
		{
		}

		private bool IsValidNesting()
		{
			return false;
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
