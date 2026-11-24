using UnityCommon;
using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(Animator))]
	public class ToggleObjectAnimator : BaseObjectAnimator
	{
		[SerializeField]
		private bool _isCheckedByDefault;

		[RequiredField]
		[Tooltip("Когда собраны все объекты в этой группе, объект на можно нажать")]
		[SerializeField]
		private CompoundObjectsEventsHandler _objectsHandler;

		[SerializeField]
		private UnityEvent _onCheckedOnEvent;

		[SerializeField]
		private UnityEvent _onCheckedOffEvent;

		public readonly Message<bool> m_onCheckedChanged;

		private Animator _animator;

		private AnimatorUpdater _animatorUpdater;

		private bool _animatorActivated;

		private bool _checkedParamExists;

		private bool _isChecked;

		private int _placedFrame;

		private static readonly int CHECKED_PARAM;

		public CompoundObjectsEventsHandler m_objectsHandler => null;

		public override bool m_allPlaced => false;

		public bool m_isChecked => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAllObjectsPlaced(CompoundObjectsEventsHandler eventsHandler, ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		private void CalcExistsParams()
		{
		}

		private bool CheckAllPlaced()
		{
			return false;
		}

		private void ToggleIsChecked()
		{
		}

		public void SetIsChecked(bool isOpened)
		{
		}

		private void OnIsCheckedChanged(bool isOpened)
		{
		}

		private void ActivateAnimator()
		{
		}

		public override void OnTap(Vector3 hitPoint)
		{
		}

		public override void OnHoverStart()
		{
		}
	}
}
