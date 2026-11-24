using UnityEngine;

namespace GameInput
{
	[CreateAssetMenu(fileName = "ControllerGlyphConfig", menuName = "Configs/ControllerGlyphConfig", order = 0)]
	public class ControllerGlyphConfig : ScriptableObject
	{
		public Sprite m_mouseSprite;

		public Sprite m_xboxSprite;

		public Sprite m_playstationSprite;

		public Sprite m_nintendoSwitchSprite;
	}
}
