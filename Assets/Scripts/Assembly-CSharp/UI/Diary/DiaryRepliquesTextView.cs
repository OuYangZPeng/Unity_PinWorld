using Subtitles;
using TMPro;
using UnityEngine;

namespace UI.Diary
{
	[RequireComponent(typeof(TextMeshProUGUI))]
	public class DiaryRepliquesTextView : MonoBehaviour
	{
		[SerializeField]
		private string _customLang;

		[SerializeField]
		private RepliqueList[] _repliqueLists;

		private TextMeshProUGUI _tmp;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void LoadText()
		{
		}

		private string GetRepliquesText(string langStr)
		{
			return null;
		}
	}
}
