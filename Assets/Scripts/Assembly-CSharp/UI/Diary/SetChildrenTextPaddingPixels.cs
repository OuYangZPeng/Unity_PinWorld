using System.Collections.Generic;
using UnityEngine;

namespace UI.Diary
{
	public class SetChildrenTextPaddingPixels : MonoBehaviour
	{
		[SerializeField]
		private Transform _customRoot;

		[SerializeField]
		private float _paddingPixels;

		[SerializeField]
		private string _textsWithTag;

		private static readonly List<DiaryRepliqueTextLayoutElement> _LayoutElements;

		private readonly HashSet<DiaryRepliqueTextLayoutElement> _hashSet;

		public float m_paddingPixels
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

		public void ApplyPaddingPixels(bool forceUpdate)
		{
		}

		private Transform GetRoot()
		{
			return null;
		}
	}
}
