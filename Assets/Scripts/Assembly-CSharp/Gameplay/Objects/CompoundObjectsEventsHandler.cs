using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Objects
{
	[ExecuteAfter(typeof(LevelObjectsLoader))]
	public class CompoundObjectsEventsHandler : MonoBehaviour
	{
		private static readonly HashSet<ObjectPart> TMP_PARTS;

		public readonly Message<CompoundObjectsEventsHandler, ObjectPart, bool> m_onAssemble;

		[SerializeField]
		private UnityEvent _onAlreadyAssembledEvent;

		[SerializeField]
		private UnityEvent _onAssembleEvent;

		[Tooltip("Искать объекты среди дочерних объектов текущего объекта(сам объект не считается)")]
		[SerializeField]
		private bool _findInSelf;

		[Tooltip("Исключить Object Part который находится на текущем объекте, иначе если такой компонент существует, он добавится в список")]
		[SerializeField]
		private bool _ignoreSelf;

		[Tooltip("Искать только среди объектов которые изначально добавляются в панельку. Т.е. у которых не стоит галочка Dont Auto Add To Panel")]
		[SerializeField]
		private bool _checkOnlyObjectsOnPanel;

		[Tooltip("Включать неактивные объекты")]
		[SerializeField]
		private bool _includeInactiveObjects;

		[Tooltip("Искать только объекты в текущей вложенности")]
		[SerializeField]
		private bool _searchOnlyInCurrentNesting;

		[FormerlySerializedAs("_findChildren")]
		[Tooltip("Искать объекты внутри списка Objects. Иначе будет использоваться компонент на указанном объекте, или первый попавшийся вложенный объект")]
		[SerializeField]
		private bool _findChildrenInObjects;

		[SerializeField]
		private List<GameObject> _objects;

		[SerializeField]
		private List<ObjectPart> _ignoreObjects;

		private readonly HashSet<ObjectPart> _parts;

		private readonly HashSet<ObjectPart> _completedParts;

		private static readonly HashSet<ObjectPart> OBJECT_PARTS_SET;

		private int? _compoundLevel;

		private ObjectPart _parentNestingObjectPart;

		private NestingLevelManager _nestingLevelManager;

		public IReadOnlyCollection<ObjectPart> m_parts => null;

		public IReadOnlyCollection<ObjectPart> m_completedParts => null;

		public bool m_allCompleted => false;

		public int m_allCount => 0;

		private void Awake()
		{
		}

		private bool CheckValid(ObjectPart part)
		{
			return false;
		}

		private static void GetObjectPartsInChildren(Transform t, HashSet<ObjectPart> resParts, bool includeInactive)
		{
		}

		private void OnDestroy()
		{
		}

		private void Subscribe()
		{
		}

		private void Unscribe()
		{
		}

		private void OnObjectPlace(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}
	}
}
