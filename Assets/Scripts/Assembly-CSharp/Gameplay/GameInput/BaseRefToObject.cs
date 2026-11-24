using UnityEngine;

namespace Gameplay.GameInput
{
	public abstract class BaseRefToObject : MonoBehaviour
	{
		public abstract Transform m_targetTransform { get; }
	}
}
