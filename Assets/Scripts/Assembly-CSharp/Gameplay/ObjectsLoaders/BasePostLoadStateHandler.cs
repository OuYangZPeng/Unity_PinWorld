using UnityEngine;

namespace Gameplay.ObjectsLoaders
{
	public abstract class BasePostLoadStateHandler : MonoBehaviour
	{
		public abstract void OnPostLoadState();
	}
}
