using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif
using UnityEngine.UI;

namespace UI.HUD
{
	public class PauseLangButton : MonoBehaviour
	{
		public readonly Message<PauseLangButton> m_onClick;

		[SerializeField]
		private GameObject _selectedObject;

		[SerializeField]
		private Button _button;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private Locale _locale;
#endif

		private bool _isSelected;

#if PINWORLD_ENABLE_LOCALIZATION
		public Locale m_locale => null;
#endif

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void SetSelected(bool selected)
		{
		}

		private void OnClick()
		{
		}
	}
}
