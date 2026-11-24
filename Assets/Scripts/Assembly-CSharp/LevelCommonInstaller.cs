using Gameplay;
using Gameplay.GameInput;
using UI.HUD;
using UnityEngine;

public class LevelCommonInstaller : MonoBehaviour
{
	public NestingLevelManager m_levelManager;

	[SerializeField]
	private GameInputController _gameInputController;

	[SerializeField]
	private LevelCompleteHandler _levelCompleteHandler;

	[SerializeField]
	private TakeObjectScreenView _takeObjectScreenView;

	[SerializeField]
	private TakeMonkScreenView _takeMonkScreenView;

	[SerializeField]
	private DayNightHandler _dayNightHandler;

	[SerializeField]
	private LevelCompletionHandler _levelCompletionHandler;

	public void InstallBindings()
	{
	}
}
