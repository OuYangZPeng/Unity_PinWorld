using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "ObjectFaderConfig", menuName = "Configs/ObjectFaderConfig", order = 0)]
	public class ObjectFaderConfig : ScriptableObject
	{
		public AnimationCurve m_fadeInCurve;

		public AnimationCurve m_fadeOutCurve;

		public float m_fadeInTime;

		public float m_fadeOutTime;

		public Shader m_customLitShader;
	}
}
