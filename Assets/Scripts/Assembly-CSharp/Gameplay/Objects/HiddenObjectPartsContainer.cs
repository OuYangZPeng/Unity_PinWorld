using System.Collections.Generic;
using Gameplay.ObjectsLoaders;
using UnityEngine;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class HiddenObjectPartsContainer : BasePostLoadStateHandler, IPrebakeHandler
#else
	public class HiddenObjectPartsContainer : BasePostLoadStateHandler
#endif
	{
		[SerializeField]
		private bool _deactivateHiddenObjectsOnStart;

		[SerializeField]
		private bool _autoFix;

		[SerializeField]
		private Transform[] _customObjectRoots;

		[HideInInspector]
		[SerializeField]
		private List<ObjectPart> _objects;

		[HideInInspector]
		[SerializeField]
		private List<ObjectPart> _hiddenObjects;

		private ObjectsPanel _objectsPanel;

		private LevelProgressController _levelProgressController;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private LevelSwitcher _levelSwitcher;

		private HashSet<ObjectPart> _readyForPlace;

		private static readonly List<ObjectPart> _OBJECT_PARTS;

		private static readonly List<ObjectPart> _TMP_OBJECTS;

		private void Start()
		{
		}

		public override void OnPostLoadState()
		{
		}

		private void OnObjectPlace(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void Awake()
		{
		}

		public void OnPrebake()
		{
		}

		private void ValidateObjects(bool logsEnabled, out bool invalidIgnoreRepliques, out bool invalidGroup)
		{
			invalidIgnoreRepliques = default;
			invalidGroup = default;
		}
	}
}
