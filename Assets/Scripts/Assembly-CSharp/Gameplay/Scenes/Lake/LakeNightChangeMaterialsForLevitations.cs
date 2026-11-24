using System.Collections.Generic;
using UnityCommon.Data;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class LakeNightChangeMaterialsForLevitations : MonoBehaviour
	{
		[SerializeField]
		private Material _material;

		[SerializeField]
		private SerializedHashSet<LevitationObject>.Type _ignoreObjects;

		private static readonly List<Renderer> _Renderers;

		private static readonly List<Material> _Materials;

		private static readonly List<LevitationObject> _LevitationObjects;

		private void Awake()
		{
		}
	}
}
