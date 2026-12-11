using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Settings.SettingItems
{
	public abstract class BaseSettingItem : MonoBehaviour
	{
		public bool m_applyImmediately;

		public bool m_cancelable;

		[SerializeField]
		protected SettingItemSelectionView _settingItemSelectionView;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _description;
#endif

		private bool _initialized;

		protected bool m_isLoading;

#if PINWORLD_ENABLE_LOCALIZATION
		public LocalizedString m_description => null;
#endif

		public abstract bool m_isModified { get; }

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void OnGamepadLeftPressed()
		{
		}

		protected virtual void OnGamepadRightPressed()
		{
		}

		protected virtual void OnGamepadActionPressed(bool firstFramePressed)
		{
		}

		public void Init()
		{
		}

		public void Load()
		{
		}

		public void ManualDestroy()
		{
		}

		protected abstract void OnInit();

		public abstract void OnLoad();

		public virtual void OnManualDestroy()
		{
		}

		public abstract void Store();

		public abstract void Apply();

		public abstract void Revert();

		public abstract void OnValueManualUpdated();

		public abstract void ResetToDefault();
	}
}
