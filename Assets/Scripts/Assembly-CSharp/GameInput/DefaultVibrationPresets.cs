using UnityEngine;

namespace GameInput
{
	[CreateAssetMenu(fileName = "DefaultVibrationPresets", menuName = "Configs/Input/DefaultVibrationPresets", order = 0)]
	public class DefaultVibrationPresets : ScriptableObject
	{
		public VibrationPresetConfig m_startDrag;

		public VibrationPresetConfig m_placingFirstObject;

		public VibrationPresetConfig m_placingNestingObject;

		public VibrationPresetConfig m_placingAnyObject;

		public VibrationPresetConfig m_hoverAnimatedObject;

		public VibrationPresetConfig m_hoverDoorObject;

		public VibrationPresetConfig m_hoverNestingObject;

		public VibrationPresetConfig m_hoverCollectableObject;

		public VibrationPresetConfig m_takenCollectableObject;

		public VibrationPresetConfig m_enterToNestingObject;

		public VibrationPresetConfig m_highlightGroupCompleted;

		public VibrationPresetConfig m_startCursorMagnetic;

		public VibrationPresetConfig m_objectsPanelScroll;

		public VibrationPresetConfig[] m_presets;

		[Min(0f)]
		public float m_delayHoverVibrationsAfterDrag;
	}
}
