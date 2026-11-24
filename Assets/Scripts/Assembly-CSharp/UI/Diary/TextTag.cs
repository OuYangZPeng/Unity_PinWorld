using TMPro;
using UnityEngine;

namespace UI.Diary
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class TextTag : MonoBehaviour
	{
		public string m_tag;

		private TextMeshProUGUI _text;

		public TextMeshProUGUI m_text => null;
	}
}
