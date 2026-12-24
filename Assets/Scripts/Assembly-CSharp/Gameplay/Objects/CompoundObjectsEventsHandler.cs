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

		private readonly HashSet<ObjectPart> _parts = new HashSet<ObjectPart>();
		private readonly HashSet<ObjectPart> _completedParts = new HashSet<ObjectPart>();
		private bool _complete;

		public IReadOnlyCollection<ObjectPart> m_parts => _parts;
		public IReadOnlyCollection<ObjectPart> m_completedParts => _completedParts;
		public bool m_allCompleted => _complete;
		public int m_allCount => _parts.Count;

		internal bool InitializeBlendUnlock()
		{
			if (!isActiveAndEnabled || (!HasBlendTarget(_onAlreadyAssembledEvent) && !HasBlendTarget(_onAssembleEvent)))
				return false;

			_parts.Clear();
			_completedParts.Clear();
			if (_findInSelf) AddChildren(gameObject);
			if (_objects != null)
			{
				foreach (var source in _objects)
				{
					if (source == null) continue;
					if (_findChildrenInObjects) AddChildren(source);
					else Add(source.GetComponent<ObjectPart>() ?? source.GetComponentInChildren<ObjectPart>(_includeInactiveObjects));
				}
			}
			foreach (var part in _parts)
				if (part.m_isPlaced) _completedParts.Add(part);
			_complete = _parts.Count != 0 && _completedParts.Count == _parts.Count;
			if (_complete) _onAlreadyAssembledEvent?.Invoke();
			return _parts.Count != 0 && !_complete;
		}

		internal void NotifyBlendUnlockPlacement(ObjectPart part)
		{
			if (_complete || !isActiveAndEnabled || !_parts.Contains(part) || !_completedParts.Add(part)) return;
			if (_completedParts.Count != _parts.Count) return;
			_complete = true;
			_onAssembleEvent?.Invoke();
		}

		private void AddChildren(GameObject source)
		{
			foreach (var part in source.GetComponentsInChildren<ObjectPart>(_includeInactiveObjects)) Add(part);
		}

		private void Add(ObjectPart part)
		{
			if (part == null || (_ignoreSelf && part.gameObject == gameObject) ||
				(!_includeInactiveObjects && !part.gameObject.activeInHierarchy) ||
				(_checkOnlyObjectsOnPanel && part.m_dontAutoAddToPanel) ||
				(_ignoreObjects != null && _ignoreObjects.Contains(part))) return;
			if (_searchOnlyInCurrentNesting && FindNesting(part.transform) != FindNesting(transform)) return;
			_parts.Add(part);
		}

		private static NestingObject FindNesting(Transform item)
		{
			return item.parent == null ? null : item.parent.GetComponentInParent<NestingObject>(true);
		}

		internal static bool HasBlendTarget(UnityEvent callback)
		{
			if (callback == null) return false;
			for (int i = 0; i < callback.GetPersistentEventCount(); i++)
			{
				var target = callback.GetPersistentTarget(i);
				if (target is Utils.BlendToWhiteTextureUnlockAnimation || target is Utils.BlendToWhiteTextureAnimationGroup)
					return true;
			}
			return false;
		}
	}
}
