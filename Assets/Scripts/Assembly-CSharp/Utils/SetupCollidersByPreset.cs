using System;
using System.Collections.Generic;
using UnityCommon.Data;
using UnityEngine;
using UnityEngine.Serialization;

namespace Utils
{
	public class SetupCollidersByPreset : MonoBehaviour
	{
		[Serializable]
		public class ColliderInstanceInfo
		{
			[FormerlySerializedAs("m_name")]
			public string m_searchBoneName;

			public Transform m_instance;

			public ColliderInstanceInfo(string searchBoneName, Transform instance)
			{
			}
		}

		[SerializeField]
		private SetupCollidersPresetConfig _collidersPreset;

		[SerializeField]
		private Transform _customBonesRoot;

		[Disable]
		[SerializeField]
		private List<ColliderInstanceInfo> _instances;

		[SerializeField]
		private SerializedDictionary<string, SkinnedMeshRenderer> _meshRenderersDict;
	}
}
