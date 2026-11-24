using UnityEngine;

[CreateAssetMenu(fileName = "PlacingSettings", menuName = "Settings/PlacingSettings", order = 0)]
public class PlacingSettings : ScriptableObject
{
	public CurveScriptableObject m_curveSettings;

	[Tooltip("Скорость анимации")]
	public float m_speed;

	[Tooltip("Интервал между автоматической расстановкой объектов в группе")]
	public bool m_customAutoplaceInterval;

	[Min(0f)]
	public float m_autoPlaceInterval;
}
