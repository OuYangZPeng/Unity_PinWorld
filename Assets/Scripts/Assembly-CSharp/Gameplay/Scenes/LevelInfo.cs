using UnityEngine;

namespace Gameplay.Scenes
{
	[CreateAssetMenu(fileName = "LevelInfo", menuName = "Settings/LevelInfo", order = 0)]
	public class LevelInfo : ScriptableObject
	{
		public SceneField m_scene;

		public int m_objectCount;

		public string m_guid;
	}
}
