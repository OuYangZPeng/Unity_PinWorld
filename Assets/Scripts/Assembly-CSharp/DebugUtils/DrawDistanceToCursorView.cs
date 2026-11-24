using Systems;
using UnityEngine;
using Utilities.Patterns;

namespace DebugUtils
{
	public class DrawDistanceToCursorView : AutoCreateMonoSingleton<DrawDistanceToCursorView>
	{
		private Cheats _cheats;

		private Camera _camera;

		protected override void Awake()
		{
		}

		protected override void OnDestroy()
		{
		}

		private void OnShowDistanceToCursorChanged(bool showDistanceToCursor)
		{
		}

		private void OnGUI()
		{
		}
	}
}
