using TMPro;
using UnityEngine;

namespace UI.Diary
{
	public class SetChildrenTextSize : MonoBehaviour
	{
		[SerializeField] private float _fontSize;
		[SerializeField] private bool _customCharacterSpacing;
		[SerializeField] private float _characterSpacing;
		[SerializeField] private bool _onlyTextsWithTag;
		[SerializeField] private bool _onlyRepliqueTextView;
		[SerializeField] private bool _changeColor;
		[SerializeField] private Transform _customRoot;
		[SerializeField] private Color _customColor;
		[SerializeField] private string _textsWithTag;

		public float m_fontSize
		{
			get => _fontSize;
			set { _fontSize = value; ApplySize(true); }
		}

		public float m_characterSpacing
		{
			get => _characterSpacing;
			set { _characterSpacing = value; ApplySize(true); }
		}

		private void OnEnable() => ApplySize(true);

		public void ApplySize(bool forceUpdate)
		{
			if (!forceUpdate && !isActiveAndEnabled) return;
			var root = _customRoot != null ? _customRoot : transform;
			foreach (var text in root.GetComponentsInChildren<TextMeshProUGUI>(true))
			{
				if (_onlyTextsWithTag && text.tag != _textsWithTag) continue;
				if (_onlyRepliqueTextView && text.GetComponent<RepliqueTextView>() == null) continue;
				if (_fontSize > 0f) text.fontSize = _fontSize;
				if (_customCharacterSpacing) text.characterSpacing = _characterSpacing;
				if (_changeColor) text.color = _customColor;
			}
		}
	}
}

