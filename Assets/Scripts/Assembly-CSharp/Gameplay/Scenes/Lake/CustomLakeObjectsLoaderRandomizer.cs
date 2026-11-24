using System.Collections.Generic;
using Gameplay.ObjectsLoaders;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class CustomLakeObjectsLoaderRandomizer : BaseObjectsLoaderRandomizer
	{
		[SerializeField]
		private List<ObjectPart> _firstObjects;

		public override void Shuffle(List<ObjectPart> isolationGroup)
		{
		}
	}
}
