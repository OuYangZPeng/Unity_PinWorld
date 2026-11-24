using Gameplay.Objects;
using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

namespace Gameplay.Tutorial
{
	[ExecuteAfter(typeof(CompoundObjectsEventsHandler))]
	public class MuffinZoomInArrowsView : MonoBehaviour
	{
		[Min(0f)]
		[SerializeField]
		private float _showDelay;

		[SerializeField]
		private NestingObject _muffinNestingObject;

		[SerializeField]
		private CompoundObjectsEventsHandler _tableStuffWithoutMuffinEventsHandler;

		[SerializeField]
		private GameObject[] _arrows;

		private float _timer;

		private bool _arrowsActivated;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnTableStuffAssembled(CompoundObjectsEventsHandler compoundObjectsEventsHandler, ObjectPart lastObjectPart, bool playWithSoundAndAnim)
		{
		}

		private void OnMuffinPlaced(ObjectPart objectPart, bool playWithSoundAndAnim)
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
