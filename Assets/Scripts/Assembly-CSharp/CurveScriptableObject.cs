using UnityEngine;

[CreateAssetMenu(fileName = "CurveSettings", menuName = "Settings/CurveSettings", order = 0)]
public class CurveScriptableObject : ScriptableObject
{
	public AnimationCurve m_curve;
}
