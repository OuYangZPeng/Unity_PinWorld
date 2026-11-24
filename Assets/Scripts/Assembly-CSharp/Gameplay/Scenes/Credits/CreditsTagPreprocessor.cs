using System;
using TMPro;
using UnityEngine;

namespace Gameplay.Scenes.Credits
{
	[DisallowMultipleComponent]
	[ExecuteInEditMode]
	[RequireComponent(typeof(TMP_Text))]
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

			[NonSerialized]
			public string m_textOpenStr;

			[NonSerialized]
			public string m_textCloseStr;

			[NonSerialized]
			public string m_textOpenReplaceStr;

			[NonSerialized]
			public string m_textCloseReplaceStr;
		}

		[SerializeField]
		private TagReplaceInfo[] _tags;

		private TextMeshProUGUI _target;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnValidate()
		{
		}

		private void Install()
		{
		}

		public string PreprocessText(string source)
		{
			return null;
		}
	}
}
