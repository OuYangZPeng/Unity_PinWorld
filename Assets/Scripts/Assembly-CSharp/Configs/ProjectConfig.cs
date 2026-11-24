using AchievementsSystem;
using GameInput;
using Gameplay;
using Gameplay.Scenes;
using UI.Settings;
using UnityEngine;

namespace Configs
{
	[CreateAssetMenu(fileName = "ProjectConfig", menuName = "Project/ProjectConfig", order = 0)]
	public class ProjectConfig : ScriptableObject
	{
		public CheatsConfig m_cheatsConfig;

		public NestingObjectConfig m_nestingObjectConfig;

		public GameLevelsList m_levels;

		public CursorHoverSettings m_cursorHoverSettings;

		public DefaultVibrationPresets m_defaultVibrationPresets;

		public ControllerGlyphMapDefinition m_controllerGlyphMap;

		public BaseSoundSFX m_menuAmbientSFX;

		public SettingsScreenConfig m_settingsScreenConfig;

		public AchievementsConfig m_achievementsConfig;
	}
}
