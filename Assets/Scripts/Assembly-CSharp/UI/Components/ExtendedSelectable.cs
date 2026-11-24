using System;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Components
{
	public class ExtendedSelectable : Selectable
	{
		public readonly Message<ExtendedSelectable> m_beforeFindSelectableOnUp;

		public readonly Message<ExtendedSelectable> m_beforeFindSelectableOnLeft;

		public readonly Message<ExtendedSelectable> m_beforeFindSelectableOnRight;

		public readonly Message<ExtendedSelectable> m_beforeFindSelectableOnDown;

		[NonSerialized]
		public float m_nextAvailableSelectionUnscaledTime;

		[SerializeField]
		private BaseSoundSFX _gamepadSelectionSFX;

		private static int _lastGamepadSelectionFrame;

		protected override void OnDestroy()
		{
		}

		public override Selectable FindSelectableOnUp()
		{
			return null;
		}

		public override Selectable FindSelectableOnDown()
		{
			return null;
		}

		public override Selectable FindSelectableOnLeft()
		{
			return null;
		}

		public override Selectable FindSelectableOnRight()
		{
			return null;
		}

		protected override void DoStateTransition(SelectionState state, bool instant)
		{
		}
	}
}
