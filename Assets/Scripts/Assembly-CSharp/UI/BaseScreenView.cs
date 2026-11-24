using GameInput;
using UnityEngine;
using UnityEngine.UI;

namespace UI
{
	public abstract class BaseScreenView : MonoBehaviour, IScreen
	{
		[SerializeField]
		protected Selectable _gamepadFirstSelectedItem;

		[SerializeField]
		protected bool _allowOnlySettingItemSelection;

		[SerializeField]
		protected bool _cacheSelection;

		public readonly Message m_onClose;

		protected bool _focused;

		protected GameObject _lastSelectedGameObject;

		protected InputController _inputController;

		protected ActiveScreenController _activeScreenController;

		protected bool _showed;

		private int? _prevActiveMap;

		protected abstract bool m_autoActivateMenuInput { get; }

		public abstract bool m_autoDisableCamera { get; }

		public virtual Selectable m_gamepadFirstSelectedItem => null;

		protected virtual void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void OnDestroy()
		{
		}

		public virtual void Show()
		{
		}

		public virtual void Hide()
		{
		}

		public virtual void OnFocus(bool focus, IScreen nextScreen)
		{
		}

		public virtual void OnUpdate(InputController inputController)
		{
		}

		protected virtual void UpdateSelection()
		{
		}

		protected virtual bool CheckBackPressed(InputController inputController)
		{
			return false;
		}

		public virtual void UpdateBackPressed(InputController inputController)
		{
		}

		public abstract bool CanTogglePause();
	}
}
