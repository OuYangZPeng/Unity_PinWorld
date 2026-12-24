using System;
using System.Globalization;
using TMPro;
using UnityEngine;

namespace Gameplay.Scenes.Credits
{
	[DisallowMultipleComponent]
	[ExecuteAlways]
	[RequireComponent(typeof(TextMeshProUGUI))]
	public sealed class CreditsTagPreprocessor : MonoBehaviour, ITextPreprocessor
	{
		[Serializable]
		private class TagReplaceInfo
		{
			public string m_tag;
			public bool m_useColor;
			public Color m_textColor;
			public bool m_useSize;
			public float m_textSize;
			public string m_customTagOpen;
			public string m_customTagClose;
		}

		[SerializeField]
		private TagReplaceInfo[] _tags;

		private TextMeshProUGUI _target;

		private void OnEnable()
		{
			_target = GetComponent<TextMeshProUGUI>();
			if (!_target) return;
			_target.textPreprocessor = this;
			_target.SetAllDirty();
		}

		private void OnDisable()
		{
			if (!_target || !ReferenceEquals(_target.textPreprocessor, this)) return;
			_target.textPreprocessor = null;
			_target.SetAllDirty();
		}

		private void OnValidate()
		{
			if (_target && isActiveAndEnabled) _target.SetAllDirty();
		}

		public string PreprocessText(string source)
		{
			if (string.IsNullOrEmpty(source) || _tags == null) return source;
			foreach (var tag in _tags)
			{
				if (tag == null || string.IsNullOrEmpty(tag.m_tag)) continue;
				string color = tag.m_useColor ? "<color=#" + ColorUtility.ToHtmlStringRGBA(tag.m_textColor) + ">" : "";
				string size = tag.m_useSize ? "<size=" + tag.m_textSize.ToString(CultureInfo.InvariantCulture) + ">" : "";
				string opening = color + size + tag.m_customTagOpen;
				string closing = tag.m_customTagClose + (tag.m_useSize ? "</size>" : "") + (tag.m_useColor ? "</color>" : "");
				source = source.Replace("<" + tag.m_tag + ">", opening).Replace("</" + tag.m_tag + ">", closing);
			}
			return source;
		}
	}
}
