using Configs;
using UnityEngine;

namespace Gameplay.Scenes
{
	[CreateAssetMenu(fileName = "GameLevelsList", menuName = "Settings/GameLevelsList", order = 0)]
	public class GameLevelsList : ScriptableObject
	{
		public GameLevelInfo m_bootLevelInfo;

		public GameLevelInfo m_bootLevelDemoInfo;

		public GameLevelInfo m_roomLevelInfo;

		public GameLevelInfo m_foxyLevelInfo;

		public GameLevelInfo m_villageLevelInfo;

		public GameLevelInfo m_atticLevelInfo;

		public GameLevelInfo m_benLevelInfo;

		public GameLevelInfo m_fightLevelInfo;

		public GameLevelInfo m_backpackLevelInfo;

		public GameLevelInfo m_travelLevelInfo;

		public GameLevelInfo m_shipLevelInfo;

		public GameLevelInfo m_lakeLevelInfo;

		public GameLevelInfo m_lakeNightLevelInfo;

		public GameLevelInfo m_togetherLevelInfo;

		public GameLevelInfo m_kitchenLevelInfo;

		public GameLevelInfo m_lastSceneLevelInfo;

		public LevelInfo m_endingStarsLevelInfo;

		public SceneField m_mapMenuScene;

		public SceneField m_hudScene;

		public SceneField m_selectLanguageScene;

		public SceneField m_creditsScene;

		public GameLevelInfo[] m_levels;

		public void InstallBindings()
		{
		}

		public int GetLevelIndex(GameLevelInfo gameLevelInfo)
		{
			return m_levels == null || gameLevelInfo == null ? -1 : System.Array.IndexOf(m_levels, gameLevelInfo);
		}

		public GameLevelInfo GetBootLevel(bool isDemoBuild)
		{
			return isDemoBuild && m_bootLevelDemoInfo != null ? m_bootLevelDemoInfo : m_bootLevelInfo;
		}

		public GameLevelInfo GetNextLevel(DemoBuildSettings demoBuildSettings, ProgressManager progressManager, out bool needShowTitle)
		{
			needShowTitle = false;
			if (m_levels == null) return null;
			var settings = demoBuildSettings == null ? null : demoBuildSettings.m_settings;
			int limit = m_levels.Length;
			if (demoBuildSettings != null && demoBuildSettings.m_isDemoBuild && settings != null && settings.m_availableLevelsCount > 0)
				limit = Mathf.Min(limit, settings.m_availableLevelsCount);
			for (int i = 0; i < limit; i++)
			{
				var level = m_levels[i];
				if (level == null || level == m_bootLevelInfo || level == m_bootLevelDemoInfo || level.m_levelInfo == null) continue;
				if (level == m_roomLevelInfo && settings != null && settings.m_disableAndSkipRoomLevel) continue;
				var data = progressManager == null ? null : progressManager.GetLevelByGuid(level.m_levelInfo.m_guid);
				if (data != null && data.m_isCompleted) continue;
				needShowTitle = data == null || data.NeedShowTitle();
				return level;
			}
			return null;
		}
	}
}
