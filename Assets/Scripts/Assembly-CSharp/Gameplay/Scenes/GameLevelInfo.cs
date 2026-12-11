using System;
using UnityEngine;

namespace Gameplay.Scenes
{
	[CreateAssetMenu(fileName = "GameLevelInfo", menuName = "Settings/GameLevelInfo", order = 0)]
	public class GameLevelInfo : ScriptableObject
	{
		public SceneField m_transitionScene;

		public Color m_transitionColor;

		[RequiredField]
		public LevelInfo m_levelInfo;

		public void LoadScene(bool showTitle, bool async = true)
		{
			PinWorldEntryFlow.LoadLevel(this);
		}

		public void LoadScene(Color fadeColor, bool showTitle, bool async = true, Color? enterFadeColor = null, Action<object> extraBindingsMethod = null)
		{
			if (extraBindingsMethod != null) throw new NotSupportedException("Reconstructed entry flow does not provide a Zenject container.");
			PinWorldEntryFlow.LoadLevel(this);
		}
	}
}
