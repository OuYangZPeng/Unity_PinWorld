using System.Collections.Generic;
using UnityEngine;

namespace Gameplay.Components
{
	public class CollisionPenetrationSliceUpdater : MonoBehaviour
	{
		private static CollisionPenetrationSliceUpdater _Instance;

		private readonly List<CollisionPenetrationHandler> _penetrationHandlers;

		private int _index;

		public static CollisionPenetrationSliceUpdater GetOrCreate()
		{
			return null;
		}

		public void Add(CollisionPenetrationHandler collisionPenetrationHandler)
		{
		}

		public void Remove(CollisionPenetrationHandler collisionPenetrationHandler)
		{
		}

		private void FixedUpdate()
		{
		}
	}
}
