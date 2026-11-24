using Subtitles;
using TMPro;
using UI.Components;
using UnityEngine;

namespace UI.Diary
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class RepliqueTextView : MonoBehaviour
	{
		private sealed class RemoveFirstSpacePreprocessor : ITextPreprocessor
		{
			private readonly TMP_Text _text;

			public RemoveFirstSpacePreprocessor(TMP_Text text)
			{
			}

			public string PreprocessText(string text)
			{
				return null;
			}
		}

		[SerializeField]
		private int _addOffset;

		[SerializeField]
		private GameObject _nextImage;

		[SerializeField]
		private RepliqueReference _repliqueReference;

		[SerializeField]
		private DiaryCalcTextFontSize _fontSizeRef;

		private TextMeshProUGUI _tmp;

		public GameObject m_nextImage => null;

		public RepliqueReference m_repliqueReference
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public TextMeshProUGUI m_tmp => null;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private static void SetupPreprocessors(TMP_Text first)
		{
		}

		private void UpdateText(string langStr)
		{
		}

		private static string GetRepliqueText(Replique replique, string langStr, float space)
		{
			return null;
		}

		public void LoadText()
		{
		}
	}
}
