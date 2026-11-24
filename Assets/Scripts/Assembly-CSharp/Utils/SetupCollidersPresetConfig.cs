using System;
using System.Collections.Generic;
using UnityEngine;

namespace Utils
{
	[CreateAssetMenu(fileName = "SetupCollidersPreset", menuName = "Configs/SetupCollidersPreset", order = 0)]
	public class SetupCollidersPresetConfig : ScriptableObject
	{
		public enum ColliderType
		{
			Sphere = 0,
			Capsule = 1,
			Mesh = 2
		}

		[Serializable]
		public class BoneInfo
		{
			public string m_searchBoneName;

			public ColliderType m_colliderType;

			public Vector3 m_localPosition;

			public Vector3 m_localRotation;

			public Vector3 m_localScale;

			public Vector3 m_colliderCenter;

			public float m_radius;

			public float m_height;

			public bool m_convex;
		}

		public List<BoneInfo> m_boneInfos;
	}
}
