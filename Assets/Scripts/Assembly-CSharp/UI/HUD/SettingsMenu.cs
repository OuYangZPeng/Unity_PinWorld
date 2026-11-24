using Configs;
using UnityEngine;

namespace UI.HUD
{
	public class SettingsMenu : BaseSettingsMenu
	{
		[SerializeField]
		private bool _resetSettingsWithProgress;

		private ProjectConfig _projectConfig;

		private DemoBuildSettings _demoBuildSettings;

		private ProgressManager _progressManager;

		protected override void OnDisable()
		{
		}

		public void OnClearProgressClick()
		{
		}
	}
}
