using System.Collections.Generic;
using Gameplay.ObjectsLoaders;
using UnityEngine;
using Utils;

namespace Gameplay.Objects
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class IgnoreFromRepliqueContainer : BasePostLoadStateHandler, IPrebakeHandler
#else
	public class IgnoreFromRepliqueContainer : BasePostLoadStateHandler
#endif
	{
		[HideInInspector]
		[SerializeField]
		private List<ObjectPart> _objects;

		private static readonly List<ObjectPart> _OBJECT_PARTS;

		public override void OnPostLoadState()
		{
		}

		public void OnPrebake()
		{
		}
	}
}
