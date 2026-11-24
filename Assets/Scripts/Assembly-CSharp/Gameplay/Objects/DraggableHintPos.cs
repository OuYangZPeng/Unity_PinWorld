using UnityEngine;

namespace Gameplay.Objects
{
	[DisallowMultipleComponent]
	[RequireComponent(typeof(LevitationOrGravitationObjectBase))]
	public class DraggableHintPos : MonoBehaviour
	{
		public int m_minObjectsToActivate;

		public HintCameraPosInfo m_hintCameraPosInfo;

		public bool CanActivate(int totalObjectsCount)
		{
			return false;
		}
	}
}
