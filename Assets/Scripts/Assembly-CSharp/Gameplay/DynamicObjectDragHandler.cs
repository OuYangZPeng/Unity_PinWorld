using UnityEngine;

namespace Gameplay
{
	[RequireComponent(typeof(LevitationOrGravitationObjectBase))]
	public class DynamicObjectDragHandler : MonoBehaviour
	{
		[SerializeField]
		private BaseSoundSFX _startDragSFX;

		private ObjectsPanel _objectsPanel;

		private LevitationOrGravitationObjectBase _targetObject;

		private void Awake()
		{
		}

		private void OnPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}
	}
}
