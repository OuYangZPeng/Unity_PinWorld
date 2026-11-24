using System.Text;
using Configs;
using TMPro;
using UnityEngine;

namespace GameInput
{
	public abstract class BaseTextSwitcherByControllerType : MonoBehaviour
	{
		public bool m_useAnyGamepad;

		private ProjectConfig _projectConfig;

		private TextMeshProUGUI _label;

		private InputController _inputController;

		private static readonly StringBuilder _TempSB;

		public abstract string m_textForMouseKeyboard { get; }

		public abstract string m_textForAnyGamepad { get; }

		public abstract string m_textForNintendoGamepad { get; }

		public abstract string m_textForPlaystationGamepad { get; }

		public abstract string m_textForXboxGamepad { get; }

		private void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		private void OnInputControllerChanged()
		{
		}

		protected void UpdateText()
		{
		}

		protected string DecodeText(string rawText)
		{
			return null;
		}

		public static string DecodeText(InputController inputController, ControllerGlyphMapDefinition glyphMap, string rawText)
		{
			return null;
		}

		private static string GetDecodedActionString(InputController inputController, ControllerGlyphMapDefinition glyphMap, string keyword, string colorHexValue)
		{
			return null;
		}

		public static string GetTextWithoutTags(string rawText)
		{
			return null;
		}
	}
}
