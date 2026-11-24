using UnityEngine;

namespace Gameplay
{
	public class AdditionalSpecularLightController : IInitializable
	{
		private static readonly int _AdditionalSpecularLightColorId;

		private static readonly int _AdditionalSpecularLightDirId;

		private static readonly int _AdditionalGlobalSpecularSmoothnessId;

		private static Color _AdditionalSpecularLightColor;

		private static Vector3 _AdditionalSpecularLightDir;

		private static float _AdditionalSpecularSmoothness;

		public void Initialize()
		{
		}

		public void SetColor(Color color)
		{
		}

		public void SetDirection(Vector3 dir)
		{
		}

		public void SetSmoothness(float smoothness)
		{
		}

		public static void SetGlobalColor(Color color)
		{
		}

		public static void SetGlobalDirection(Vector3 dir)
		{
		}

		public static void SetGlobalSmoothness(float smoothness)
		{
		}
	}
}
