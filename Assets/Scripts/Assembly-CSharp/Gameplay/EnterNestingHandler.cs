using UnityEngine;
using UnityEngine.Events;

namespace Gameplay
{
	public class EnterNestingHandler : MonoBehaviour
	{
		public NestingObject m_nestingObject;

		public UnityEvent m_beforeEnterNesting;

		public UnityEvent m_enterNestingClone;

		private LevelSwitcher _levelSwitcher;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnBeforeNestingLevelSwitch(ObjectPart objectPart, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}
	}
}
