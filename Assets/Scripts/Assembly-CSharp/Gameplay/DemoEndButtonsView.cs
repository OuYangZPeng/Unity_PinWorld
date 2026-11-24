using GameInput;
using UI;
using UI.Components;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace Gameplay
{
	public class DemoEndButtonsView : MonoBehaviour, IScreen
	{
		[SerializeField]
		private bool _allowOnlySettingItemSelection;

		[SerializeField]
		private Camera _camera;

		[SerializeField]
		protected Selectable _gamepadFirstSelectedItem;

		[SerializeField]
		protected ExtendedSelectable[] _selectables;

		public readonly Message m_onBackPressed;

		public readonly Message<InputController> m_onUpdate;

		public readonly Message m_onBeforeDestroy;

		private ActiveScreenController _activeScreenController;

		private InputController _inputController;

		private bool _active;

		public bool m_autoDisableCamera => false;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		public void OnButtonsRectHover(BaseEventData eventData)
		{
		}

		public void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public void OnUpdate(InputController inputController)
		{
		}

		public void UpdateBackPressed(InputController inputController)
		{
		}

		public bool CanTogglePause()
		{
			return false;
		}

		protected virtual bool CheckBackPressed(InputController inputController)
		{
			return false;
		}

		private void SetActive(bool active)
		{
		}

		private void UpdateSelection()
		{
		}

		private void OnBeforeFindSelectableOnLeft(ExtendedSelectable selectable)
		{
		}

		private void OnBeforeFindSelectableOnRight(ExtendedSelectable selectable)
		{
		}

		private void OnBeforeFindSelectableOnUp(ExtendedSelectable selectable)
		{
		}

		private void OnBeforeFindSelectableOnDown(ExtendedSelectable selectable)
		{
		}

		private void Deactivate(ExtendedSelectable selectable, Vector2 offset)
		{
		}
	}
}
