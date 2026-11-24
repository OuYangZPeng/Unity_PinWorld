using UnityEngine;

namespace UI.Sprite
{
	[CreateAssetMenu(fileName = "SpriteAnimatorSettings", menuName = "Settings/SpriteAnimatorSettings", order = 0)]
	public class SpriteAnimatorSettings : ScriptableObject
	{
		[Range(1f, 60f)]
		public int fps;
	}
}
