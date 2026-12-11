using Configs;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

public class BootSceneInitializer : MonoBehaviour
{
	[SerializeField]
	private DemoBuildSettings _demoBuildSettings;

	[SerializeField]
	private ProjectConfig _projectConfig;

	[SerializeField]
	private SceneField _selectLanguageScene;

	private void Awake()
	{
		PinWorldEntryFlow.Configure(_projectConfig, _demoBuildSettings);
		LoadNextScene();
	}

	private void OnDestroy()
	{
	}

#if PINWORLD_ENABLE_LOCALIZATION
	private void OnLocalizationChanged(Locale locale)
	{
	}
#endif

	private void LoadNextScene()
	{
		PinWorldEntryFlow.ShowTwoLevelMenu();
	}
}
