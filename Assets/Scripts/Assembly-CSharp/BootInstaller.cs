#if PINWORLD_ENABLE_FEEDBACK_SDK
using BugReport;
#endif
using Configs;
using UI.SideNotification;
using UnityEngine;

public class BootInstaller : MonoBehaviour
{
	[SerializeField]
	private Boot.Settings _settings;

	[SerializeField]
	private ProjectConfig _projectConfig;

	[SerializeField]
	private DemoBuildSettings _demoBuildSettings;

#if PINWORLD_ENABLE_FEEDBACK_SDK
	[SerializeField]
	private BugReportController _bugReportControllerPrefab;
#endif

	[SerializeField]
	private AchievementNotificationController _achievementNotificationController;

	public void InstallBindings()
	{
	}
}
