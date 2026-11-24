using UnityEngine;

namespace Gameplay.Components
{
	public class IgnoreFromGrayscale : MonoBehaviour
	{
		public enum IgnoreNestingMode
		{
			Always = 0,
			OnlyInNesting = 1,
			OnlyInParent = 2
		}

		public enum Mode
		{
			IgnoreRenderer = 0,
			IgnoreMaterials = 1
		}

		public IgnoreNestingMode m_ignoreNestingMode;

		public Mode m_mode;

		public Material[] m_ignoreMaterials;
	}
}
