using Gameplay.GameInput;
using UnityEngine;

namespace GameplayPhysics
{
	public class RefToObjectPart : BaseRefToObject
	{
		public ObjectPart m_objectPart;

		public override Transform m_targetTransform => null;
	}
}
