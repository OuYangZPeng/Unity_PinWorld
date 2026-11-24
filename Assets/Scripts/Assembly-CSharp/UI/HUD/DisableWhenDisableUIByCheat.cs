using System.Collections.Generic;
using Systems;
using Common;
using UnityEngine;

namespace UI.HUD
{
	public class DisableWhenDisableUIByCheat : MonoBehaviour
	{
		[SerializeField]
		private bool _deactivateObject;

		[SerializeField]
		private Behaviour[] _components;

		private readonly List<Behaviour> _disabledComponents;

		private Cheats _cheats;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void OnEnable()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnDeactivateUIChanged(bool deactivated)
		{
		}

		private void SetDisabled(bool disabled)
		{
		}

		private void RestoreDisabledComponents()
		{
		}
	}
}
