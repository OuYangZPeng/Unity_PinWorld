using GameInput;
using UnityEngine;

namespace Gameplay.Objects
{
	[CreateAssetMenu(fileName = "HintSystemConfig", menuName = "Configs/HintSystemConfig", order = 0)]
	public class HintSystemConfig : ScriptableObject
	{
		[Tooltip("Задержка перед отображением кнопки подсказки, после последнего установленного объекта")]
		public float m_delayBeforeHint;

		public float m_delayBeforeMoveToLocation;

		public CurveScriptableObject m_autorotateTargetCurve;

		[Header("Когда начинаем перетаскивать объект используя подсказку")]
		public VibrationPresetConfig m_vibrationHintDragStart;

		[Header("Когда ставим объект используя подсказку")]
		public VibrationPresetConfig m_vibrationHintPlaced;

		[Header("Когда подсказка из неактивного превращается в активный")]
		public VibrationPresetConfig m_vibrationHintEnabled;

		[Header("Когда активируем режим подсказки по кнопке")]
		public VibrationPresetConfig m_vibrationHintClickActivated;

		[Header("Когда деактивируем режим подсказки по кнопке")]
		public VibrationPresetConfig m_vibrationHintClickDeactivated;
	}
}
