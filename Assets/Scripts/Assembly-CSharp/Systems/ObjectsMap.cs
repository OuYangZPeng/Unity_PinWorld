using System.Collections.Concurrent;
using UnityEngine;

namespace Systems
{
	public static class ObjectsMap
	{
		public static ConcurrentDictionary<int, Object> m_objects;

		public static bool IsPlaying()
		{
			return false;
		}
	}
}
