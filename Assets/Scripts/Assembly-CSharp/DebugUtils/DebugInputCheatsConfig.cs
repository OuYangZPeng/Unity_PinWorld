using UnityEngine;

namespace DebugUtils
{
	[CreateAssetMenu(fileName = "DebugInputCheatsConfig", menuName = "Debug/Configs/DebugInputCheatsConfig", order = 0)]
	public class DebugInputCheatsConfig : ScriptableObject
	{
		[Tooltip("Задержка перед стартом")]
		[Range(0f, 5f)]
		public float m_autoRotateDelay;

		[Tooltip("Скорость вращения")]
		public float m_autoRotateSpeed;

		[Tooltip("Кнопка для активации вращения влево")]
		public KeyCode m_rotateCameraLeftKey;

		[Tooltip("Кнопка для активации вращения вправо")]
		public KeyCode m_rotateCameraRightKey;
	}
}
