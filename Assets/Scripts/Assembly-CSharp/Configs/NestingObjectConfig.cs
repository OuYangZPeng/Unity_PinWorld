using UnityEngine;

namespace Configs
{
	[CreateAssetMenu(fileName = "NestingObjectConfig", menuName = "Configs/NestingObjectConfig", order = 0)]
	public class NestingObjectConfig : ScriptableObject
	{
		public Material m_outlineMaterial;
	}
}
