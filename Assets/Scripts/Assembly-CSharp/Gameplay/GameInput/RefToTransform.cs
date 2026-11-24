using UnityEngine;

namespace Gameplay.GameInput
{
	public class RefToTransform : BaseRefToObject
	{
		public Transform m_transform;

		public override Transform m_targetTransform => null;
	}
}
