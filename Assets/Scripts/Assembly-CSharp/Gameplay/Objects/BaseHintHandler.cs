using UnityEngine;

namespace Gameplay.Objects
{
	public abstract class BaseHintHandler : MonoBehaviour
	{
		public abstract bool CanHint();

		public abstract void OnHint();
	}
}
