using System.Collections.Generic;
using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "IgnoreGrayscaleMaterialsConfig", menuName = "Configs/IgnoreGrayscaleMaterialsConfig", order = 0)]
	public class IgnoreGrayscaleMaterialsConfig : ScriptableObject, ISerializationCallbackReceiver
	{
		public Material[] m_materialsToIgnore;

		private readonly HashSet<Material> _materialsSet;

		public bool ContainsInList(Material material)
		{
			return false;
		}

		private void CacheMaterials()
		{
		}

		public void OnBeforeSerialize()
		{
		}

		public void OnAfterDeserialize()
		{
		}
	}
}
