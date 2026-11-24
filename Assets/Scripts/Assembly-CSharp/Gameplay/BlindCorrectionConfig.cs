using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "BlindCorrectionConfig", menuName = "Configs/BlindCorrectionConfig", order = 0)]
	public class BlindCorrectionConfig : ScriptableObject
	{
		public Texture2D m_originalTexture;

		public Texture2D m_protanopiaTexture;

		public Texture2D m_deuteranopiaTexture;

		public Texture2D m_tritanopiaTexture;
	}
}
