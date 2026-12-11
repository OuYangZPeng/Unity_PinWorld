using System.Collections.Generic;
using Localization;
using TMPro;
using UnityEngine;
#if PINWORLD_ENABLE_LOCALIZATION
using UnityEngine.Localization;
#endif

namespace UI.Components
{
	public class DiaryCalcTextFontSize : MonoBehaviour
	{
		[SerializeField]
		private TextMeshProUGUI _tempText;

#if PINWORLD_ENABLE_LOCALIZATION
		[SerializeField]
		private LocalizedString _customLocalizedString;
#endif

		[SerializeField]
		private LocalizeFont _localizeFont;

		[SerializeField]
		private bool _autoCalcOnEnable;

		private readonly Dictionary<char, float> _charSize;

		public float m_fontSize { get; private set; }

		private void OnEnable()
		{
		}

		public void Calc()
		{
		}
	}
}
