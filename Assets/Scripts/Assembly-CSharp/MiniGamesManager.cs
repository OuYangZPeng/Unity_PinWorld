using UnityEngine;

public class MiniGamesManager : MonoBehaviour
{
	private MiniGameStarter _current;

	public MiniGameStarter m_current => null;

	public void ActivateMiniGame(MiniGameStarter miniGame)
	{
	}

	private void OnDestroy()
	{
	}

	private void OnGameComplete()
	{
	}

	public bool IsGameActive()
	{
		return false;
	}
}
