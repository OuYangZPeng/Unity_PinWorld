using UnityEngine;

namespace UI.HUD
{
	[CreateAssetMenu(fileName = "SnapConfig", menuName = "Configs/SnapConfig", order = 0)]
	public class SnapConfig : ScriptableObject
	{
		[Header("Formula: totalRadius = Snap Distance + Place Distance Coef * {distance to object} + m_placeObjectSizeCoef * {object size}")]
		[Header("Placing/Snapping")]
		[Min(0f)]
		public float m_snapDistance;

		[Tooltip("Множитель для просчета радиуса снапа относительно радиуса притягивания. Используется только если включен режим Place While Drag")]
		[Range(0.001f, 5f)]
		public float m_snapRadiusMultiplier;

		[Tooltip("Чем больше значение, тем удобнее поставить объект с большого расстояния")]
		[Min(0f)]
		public float m_placeDistanceCoef;

		[Min(0f)]
		public float m_placeObjectSizeCoef;
	}
}
