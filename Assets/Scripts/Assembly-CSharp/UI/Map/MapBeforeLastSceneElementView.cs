using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	public class MapBeforeLastSceneElementView : MonoBehaviour
	{
		public bool m_deactivateSelf;

		public Image m_image;

		public Renderer m_renderer;

		public Material[] m_materials;

		public bool m_changeColor;

		public Color m_imageColor;

		public bool m_changeSprite;

		public UnityEngine.Sprite m_imageSprite;

		public Behaviour[] m_componentsToDisable;

		private bool _applied;

		public void Apply()
		{
		}
	}
}
