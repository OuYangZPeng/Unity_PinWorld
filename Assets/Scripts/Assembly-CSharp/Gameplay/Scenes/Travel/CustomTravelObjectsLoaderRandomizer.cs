using System.Collections.Generic;
using Gameplay.ObjectsLoaders;
using UnityEngine;
using Utils;

namespace Gameplay.Scenes.Travel
{
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	public class CustomTravelObjectsLoaderRandomizer : BaseObjectsLoaderRandomizer, IPrebakeHandler
#else
	public class CustomTravelObjectsLoaderRandomizer : BaseObjectsLoaderRandomizer
#endif
	{
		[SerializeField]
		private List<Transform> _benObjectsContainers;

		[HideInInspector]
		[SerializeField]
		private List<ObjectPart> _benObjects;

		[Range(0f, 1f)]
		[SerializeField]
		private float _placeBenObjectInForwardPercent;

		[SerializeField]
		private ObjectPart _mouse;

		[Range(0f, 1f)]
		[SerializeField]
		private float _placeMouseObjectInBackwardPercent;

		public override void Shuffle(List<ObjectPart> isolationGroup)
		{
		}

		public void OnPrebake()
		{
		}
	}
}
