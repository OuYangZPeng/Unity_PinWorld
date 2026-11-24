using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.ObjectsLoaders
{
	public abstract class BaseObjectsLoaderRandomizer : MonoBehaviour
	{
		public abstract void Shuffle(List<ObjectPart> isolationGroup);
	}
}
