using UnityEngine;

namespace shaders
{
	[CreateAssetMenu(menuName = "Configs/ShaderConfigInstaller", fileName = "ShaderConfigInstaller")]
	public class ShaderConfigInstaller : ScriptableObject
	{
		public Texture2D m_noiseTexture;

		private static readonly int _GLOBAL_NOISE;

		public void InstallBindings()
		{
		}
	}
}
