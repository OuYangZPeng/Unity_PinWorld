using UnityEngine;

namespace Gameplay
{
	[CreateAssetMenu(fileName = "CursorHoverSettings", menuName = "Settings/CursorHoverSettings", order = 0)]
	public class CursorHoverSettings : ScriptableObject
	{
		[Min(1f)]
		public int m_framesPerSecond;

		public CursorFramesConfig m_default;

		public CursorFramesConfig m_dragging;

		public CursorFramesConfig m_overUI;

		public CursorFramesConfig m_overObjectsPanel;

		public CursorFramesConfig m_collectableObject;

		public CursorFramesConfig m_nestingObject;

		public CursorFramesConfig m_doorObject;

		public CursorFramesConfig m_animatedObject;

		public CursorFramesConfig m_tapEffect;

		public CursorFramesConfig m_focusPoint;
	}
}
