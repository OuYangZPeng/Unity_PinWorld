using UnityEngine;

namespace Gameplay.AdaptiveAssistance
{
	[CreateAssetMenu(fileName = "AdaptiveAssistanceConfig", menuName = "Configs/AdaptiveAssistanceConfig", order = 0)]
	public class AdaptiveAssistanceConfig : ScriptableObject
	{
		public bool m_enabled;

		[Tooltip("Кривая зависимости прогресса от времени прохождения(значение в процентах от 0 до 100)")]
		public AnimationCurve m_curve;

		[Range(1f, 2f)]
		public float m_bufferScale;

		[Range(1.1f, 5f)]
		public float m_proGamerScale;

		[Min(1f)]
		public int m_memoryWindowSize;

		private static bool _ShowCurveFoldout;

		private const int RESOLUTION = 100;

		private static readonly Vector3[] CURVE_POINTS;

		private static readonly Vector3[] OTHER_POINTS;

		private static readonly Vector3[] _OutlinePoints;

		private static readonly Vector3[] _TmpLinePoints;
	}
}
