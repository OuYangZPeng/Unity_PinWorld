using UnityEngine;
using UnityEngine.Serialization;

namespace GameInput
{
	public class TextSwitcherByControllerType : BaseTextSwitcherByControllerType
	{
		[FormerlySerializedAs("m_textForMouseKeyboard")]
		[SerializeField]
		private string _textForMouseKeyboard;

		[FormerlySerializedAs("m_textForAnyGamepad")]
		[SerializeField]
		private string _textForAnyGamepad;

		[FormerlySerializedAs("m_textForXboxGamepad")]
		[SerializeField]
		private string _textForXboxGamepad;

		[FormerlySerializedAs("m_textForPlaystationGamepad")]
		[SerializeField]
		private string _textForPlaystationGamepad;

		[FormerlySerializedAs("m_textForNintendoGamepad")]
		[SerializeField]
		private string _textForNintendoGamepad;

		public override string m_textForMouseKeyboard => null;

		public override string m_textForAnyGamepad => null;

		public override string m_textForXboxGamepad => null;

		public override string m_textForPlaystationGamepad => null;

		public override string m_textForNintendoGamepad => null;
	}
}
