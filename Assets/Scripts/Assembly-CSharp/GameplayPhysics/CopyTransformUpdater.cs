using System.Collections.Generic;
using UnityEngine;

namespace GameplayPhysics
{
	public class CopyTransformUpdater : MonoBehaviour
	{
		private static readonly List<List<ICopyTransform>> _CopyTransforms;

		private void OnDestroy()
		{
		}

		public static void Add(ICopyTransform copyTransform)
		{
		}

		public static void Remove(ICopyTransform copyTransform)
		{
		}

		private void Update()
		{
		}
	}
}
