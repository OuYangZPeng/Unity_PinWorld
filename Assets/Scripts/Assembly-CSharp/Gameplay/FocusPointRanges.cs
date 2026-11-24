using System;
using UnityEngine;

namespace Gameplay
{
	[Serializable]
	public class FocusPointRanges
	{
		[Tooltip("Расстояние камеры по умолчанию при переходе через отдаление(зум) на этот фокус поинт.")]
		public float m_defaultDistance;

		[Delayed]
		[Tooltip("Мин/макс расстояние камеры")]
		public Vector2 m_minMaxDistance;

		[Space(10f)]
		[Tooltip("Включает настройки DOF")]
		public bool m_overrideDepthOfField;

		[Tooltip("Размытие вблизи")]
		[Range(1f, 300f)]
		public float m_focalLengthNear;

		[Tooltip("Размытие издали")]
		[Range(1f, 300f)]
		public float m_focalLengthFar;

		[Tooltip("Расстояние от камеры до фокуса(там где четко)")]
		public float m_focusDistanceNear;

		[Tooltip("Use Manual Value")]
		public bool m_manualFocusDistanceNear;

		[Tooltip("Расстояние от камеры до фокуса(там где четко)")]
		public float m_focusDistanceFar;

		[Tooltip("Use Manual Value")]
		public bool m_manualFocusDistanceFar;

		public void OnValidate()
		{
		}
	}
}
