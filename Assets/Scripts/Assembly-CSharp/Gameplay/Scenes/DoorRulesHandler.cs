using System.Collections.Generic;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class DoorRulesHandler : AnimationEventBoolHandler, IPrebakeHandler
#else
	public class DoorRulesHandler : AnimationEventBoolHandler
#endif
	{
		[SerializeField]
		private ObjectPart[] _customObjectsForUnlock;

		[SerializeField]
		private CollectableObject[] _customCollectableObjectsForUnlock;

		[SerializeField]
		private Transform _searchInChildren;

		[SerializeField]
		private bool _includeRootTransform;

		[SerializeField]
		private bool _includeInactive;

		[SerializeField]
		private List<ObjectPart> _childrenObjects;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValueChanged(bool boolValue)
		{
		}

		public void OnPrebake()
		{
		}
	}
}
