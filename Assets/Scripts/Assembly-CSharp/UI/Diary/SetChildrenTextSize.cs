using System.Collections.Generic;
using TMPro;
using UnityEngine;

namespace UI.Diary
{
	public class SetChildrenTextSize : MonoBehaviour
	{
		[SerializeField]
		private float _fontSize;

		[SerializeField]
		private bool _customCharacterSpacing;

		[SerializeField]
		private float _characterSpacing;

		[SerializeField]
		private bool _onlyTextsWithTag;

		[SerializeField]
		private bool _onlyRepliqueTextView;

		[SerializeField]
		private bool _changeColor;

		[SerializeField]
		private Transform _customRoot;

		[SerializeField]
		private Color _customColor;

		[SerializeField]
		private string _textsWithTag;

		private static readonly List<TextMeshProUGUI> _TextMeshProList;

		private readonly HashSet<TextMeshProUGUI> _hashSet;

		public float m_fontSize
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		public float m_characterSpacing
		{
			get
			{
				return 0f;
			}
			set
			{
			}
		}

		private void OnEnable()
		{
		}

		public void ApplySize(bool forceUpdate)
		{
		}

		private Transform GetRoot()
		{
			return null;
		}

		private static void AddTextRecursive(HashSet<TextMeshProUGUI> hashSet, TextMeshProUGUI text)
		{
		}

		private void ApplyColor()
		{
		}
	}
}
