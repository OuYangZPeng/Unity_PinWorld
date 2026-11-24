using UnityEngine;

namespace Lightmapping
{
	public class LightmapBakeTwoSided : MonoBehaviour
	{
		public enum Mode
		{
			TwoSided = 0,
			KeepDefault = 1
		}

		public Mode m_mode;
	}
}
