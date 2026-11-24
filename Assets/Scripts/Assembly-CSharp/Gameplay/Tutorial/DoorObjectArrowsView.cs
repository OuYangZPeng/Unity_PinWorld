using Gameplay.Objects;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Tutorial
{
	[ExecuteAfter(typeof(CompoundObjectsEventsHandler))]
	public class DoorObjectArrowsView : MonoBehaviour
	{
		[Min(0f)]
		[SerializeField]
		private float _showDelay;

		[SerializeField]
		private DoorObjectAnimator _doorObjectAnimator;

		[SerializeField]
		private GameObject[] _arrows;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private float _timer;

		private bool _arrowsActivated;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void OnDoorIsOpenedChanged(bool isOpened)
		{
		}

		private void OnDoorAssembled(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart lastObjectPart, bool playWithSoundAndAnim)
		{
		}

		private void SetArrowsActive(bool isActive)
		{
		}

		private void Update()
		{
		}
	}
}
