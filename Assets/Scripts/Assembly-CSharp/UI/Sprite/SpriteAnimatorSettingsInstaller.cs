using UnityEngine;

namespace UI.Sprite
{
	[CreateAssetMenu(fileName = "SpriteAnimatorSettingsInstaller", menuName = "Installers/SpriteAnimatorSettingsInstaller", order = 0)]
	public class SpriteAnimatorSettingsInstaller : ScriptableObject
	{
		[SerializeField]
		private SpriteAnimatorSettings _spriteAnimatorSettings;

		public void InstallBindings()
		{
		}
	}
}
