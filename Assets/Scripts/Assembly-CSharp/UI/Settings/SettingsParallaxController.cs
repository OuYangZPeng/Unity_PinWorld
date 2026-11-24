using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings
{
	public class SettingsParallaxController : MonoBehaviour
	{
		public RectTransform m_background;

		public RectTransform m_backgroundGradient;

		public Vector2 m_offsetX;

		public Vector2 m_offsetY;

		public float m_lerpFactor;

		private static Vector2 _CurrentPosition;

		private static float _TargetXPosition;

		private static GameObject _PrevSelectedGO;

		private static float _PrevCalculatedTargetY;

		private void OnEnable()
		{
		}

		private void Update()
		{
		}

		private Vector2 GetTargetPosition()
		{
			return default;
		}

		private static float CalculateYPos(Selectable selectable)
		{
			return 0f;
		}

		public static void SetCurrentTab(int tabIndex, int tabsCount)
		{
		}
	}
}
