using Gameplay.Scenes;
using UnityEngine;

namespace UI
{
	public class SceneLoadSettings
	{
		public readonly Color? m_enterFadeColor;

		public readonly Color m_fadeColor;

		public readonly GameLevelInfo m_gameLevelInfo;

		public readonly bool m_disableFadeOnEnter;

		public readonly bool m_showTitle;

		public readonly bool m_loadFromMainMenu;

		public SceneLoadSettings(Color fadeColor, GameLevelInfo gameLevelInfo, bool disableFadeOnEnter, bool showTitle, Color? enterFadeColor = null, bool loadFromMainMenu = false)
		{
		}
	}
}
