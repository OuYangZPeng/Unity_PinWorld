using UnityEngine;

namespace Gameplay.Scenes.Attic
{
	public class AtticSpiderAnimDragHandler : MonoBehaviour
	{
		private static readonly int IS_DRAG;

		[SerializeField]
		private ObjectPart _spiderObjectPart;

		private ObjectsPanel _objectsPanel;

		private Animator _cachedAnimator;

		private bool _dragging;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlace(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnPanelStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}

		private void Update()
		{
		}
	}
}
