using System;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using Common;
using Gameplay;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using Utilities.Math;

public class NestingLevelManager : MonoBehaviour
{
	public class ObjectsGroup
	{
		[CompilerGenerated]
		private sealed class _003CGetObjectsEnumerator_003Ed__12 : IEnumerator<ItemPair>, IEnumerator, IDisposable
		{
			private int _003C_003E1__state;

			private ItemPair _003C_003E2__current;

			public ObjectsGroup _003C_003E4__this;

			private int _003Ci_003E5__2;

			ItemPair IEnumerator<ItemPair>.Current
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
			public _003CGetObjectsEnumerator_003Ed__12(int _003C_003E1__state)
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

		public readonly Message<ObjectsGroup> m_onNestingObjectPlaced;

		public readonly List<ItemPair> m_panelObjects;

		public readonly List<ItemPair> m_levitationObjects;

		public readonly List<ItemPair> m_gravitationObjects;

		public readonly List<NestingObject> m_nestingObjects;

		public readonly List<ItemPair> m_hiddenLevitationObjects;

		public readonly List<ItemPair> m_visibleLevitationObjects;

		public readonly List<ItemPair> m_hiddenGravitationObjects;

		public readonly List<ItemPair> m_visibleGravitationObjects;

		public int? m_maxVisibleObjects;

		public void AddNestingObject(NestingObject nestingObject, CompositeMessagesDynamic compositeMessages)
		{
		}

		private void OnObjectPlaced(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		[IteratorStateMachine(typeof(_003CGetObjectsEnumerator_003Ed__12))]
		public IEnumerator<ItemPair> GetObjectsEnumerator()
		{
			return null;
		}
	}

	public class CurrentNestingGroups
	{
		public readonly Message<ObjectsGroup> m_onCurrentGroupChanged;

		public readonly List<ObjectsGroup> m_allGroups;

		private ObjectsGroup _currentGroup;

		public int m_currentGroupIndex;

		public ObjectsGroup m_currentGroup
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public int m_panelObjectsCount => 0;

		public int m_levitationObjectsCount => 0;

		public int m_gravitationObjectsCount => 0;

		public int m_multipleObjectsCount => 0;

		public int m_totalObjectsCount => 0;
	}

	public class NestingObjectParts
	{
		public readonly HashSet<ObjectPart> m_objectParts;

		public readonly HashSet<ObjectPart> m_nonPlacedObjectParts;

		public static readonly Message<NestingObjectParts, ObjectPart> ON_REMOVED_NON_PLACED_OBJECT;

		public void OnObjectPlace(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}
	}

	public class ItemPair
	{
		public readonly struct TargetInfo
		{
			public readonly ObjectPart m_target;

			private readonly Bounds m_targetBounds;

			public readonly Vector3 m_targetBoundsOffset;

			public Bounds m_targetBoundsWithOffset => default;

			public TargetInfo(ObjectPart target, Bounds targetBounds, Vector3 targetBoundsOffset)
			{
				m_target = null;
				m_targetBounds = default;
				m_targetBoundsOffset = default;
			}

			public TargetInfo GetUpdatedBounds()
			{
				return default;
			}
		}

		public class DraggableObjectInfo
		{
			public readonly IDraggableCloneObject m_draggableObject;

			public readonly Transform m_container;

			public readonly Vector3 m_containerLocalScale;

			public DraggableObjectInfo(IDraggableCloneObject draggableObject, Transform container, Vector3 containerLocalScale)
			{
			}
		}

		public readonly List<DraggableObjectInfo> m_draggableObjects;

		public readonly List<TargetInfo> m_targets;

		public RigBuilder m_rigBuilder;

		private float _priority;

		public IDraggableCloneObject m_cloneInPanel => null;

		public Transform m_container => null;

		public Vector3 m_containerLocalScale => default;

		public float m_priority => 0f;

		public ItemPair(ObjectPart target, IDraggableCloneObject cloneInPanel, Transform container, Vector3 containerLocalScale, Bounds targetBounds, Vector3 targetBoundsOffset)
		{
		}
	}

	public class NestingInfo
	{
		public Transform m_panelContainer;

		public Transform m_staticContainer;

		public ObjectPart m_assemblyContainerParent;

		public ObjectFocusCamera m_cachedFocusObject;

		public Vector3? m_cachedCameraPosition;

		public Vector3 m_cachedCurrentLookPos;

		public float m_cachedDistance;

		public ObjectPart m_clonedAssemblyContainer;

		public ObjectPart m_parentObjectPart;

		public readonly CurrentNestingGroups m_itemList;

		public readonly NestingObjectParts m_nestingObjectParts;

		public int m_currentItemIndex;

		public int m_placedObjectsCount;

		public Transform m_objectsContainer;

		public Vector3 m_defaultCameraPosition;

		private Vector3 _defaultCameraLook;

		public ObjectFocusCamera m_defaultFocusObject;

		public ObjectPart m_assemblyContainer => null;

		public Vector3 m_defaultCameraLook
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public void SetRootFocusPoint(ObjectFocusCamera objectFocusCamera)
		{
		}
	}

	private BaseLevelObjectsLoader _levelObjectsLoader;

	private BaseObjectsPanel _objectsPanel;

	private ObjectSelection _objectSelection;

	private TreeNode<GameObject, NestingInfo> _nestingInfoNode;

	private TreeNode<GameObject, NestingInfo> _rootInfos;

	private readonly CompositeMessagesDynamic _compositeMessages;

	private NestingInfo m_currentNestingInfo;

	private static readonly List<Component> COMPONENTS;

	private void OnDestroy()
	{
	}

	public NestingInfo AddLevel(ObjectPart levelPart, out bool alreadyExists)
	{
		alreadyExists = default;
		return null;
	}

	private void AddRoot(ObjectPart levelPart)
	{
	}

	private NestingInfo MakeData(ObjectPart levelPart, GameObject key, ObjectPart.OverrideLookMode overrideLookMode)
	{
		return null;
	}

	private void InitObjectPartsList(TreeNode<GameObject, NestingInfo> node)
	{
	}

	private void FillObjectPartsRecursive(Transform t, NestingObjectParts nestingObjectParts)
	{
	}

	public NestingInfo RemoveLevel()
	{
		return null;
	}

	public bool CurrentLevelIsNull()
	{
		return false;
	}

	public NestingInfo GetCurrentLevel()
	{
		return null;
	}

	public void ForceSetCurrentLevel(TreeNode<GameObject, NestingInfo> nestingInfoNode)
	{
	}

	public NestingInfo GetRootLevel()
	{
		return null;
	}

	public bool HasParent()
	{
		return false;
	}

	public NestingInfo GetParent()
	{
		return null;
	}

	public TreeNode<GameObject, NestingInfo> GetCurrentNode()
	{
		return null;
	}

	public NestingInfo SwitchToUpLevel()
	{
		return null;
	}
}
