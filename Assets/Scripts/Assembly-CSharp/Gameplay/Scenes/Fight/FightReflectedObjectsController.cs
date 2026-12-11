using Common;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes.Fight
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class FightReflectedObjectsController : MonoBehaviour, IPrebakeHandler
#else
	public class FightReflectedObjectsController : MonoBehaviour
#endif
	{
		[SerializeField]
		private ObjectPart _benObjectPart;

		[SerializeField]
		private NestingObject _exclamationMark;

		[SerializeField]
		private Camera _mainCamera;

		[SerializeField]
		private Transform[] _reflectedObjectContainers;

		[SerializeField]
		private Transform[] _ignoredObjects;

		[Disable]
		[SerializeField]
		private ObjectPart[] _reflectedObjectParts;

		private bool? _isMainLevel;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnBenPlaced(ObjectPart objectPart, bool withSounds)
		{
		}

		private void SetIsMainLevel(bool isMainLevel)
		{
		}

		private void OnObjectPartPlaced(ObjectPart objectPart, bool withSounds)
		{
		}

		public void OnPrebake()
		{
		}

		public void OnEnteredLastNesting()
		{
		}
	}
}
