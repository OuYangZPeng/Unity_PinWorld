using UnityEngine;

namespace UI.Diary
{
	public class SetChildrenTextPaddingPixels : MonoBehaviour
	{
		[SerializeField] private Transform _customRoot;
		[SerializeField] private float _paddingPixels;
		[SerializeField] private string _textsWithTag;

		public float m_paddingPixels
		{
			get => _paddingPixels;
			set { _paddingPixels = value; ApplyPaddingPixels(true); }
		}

		private void OnEnable() => ApplyPaddingPixels(true);

		public void ApplyPaddingPixels(bool forceUpdate)
		{
			if (!forceUpdate && !isActiveAndEnabled) return;
			var root = _customRoot != null ? _customRoot : transform;
			foreach (var element in root.GetComponentsInChildren<DiaryRepliqueTextLayoutElement>(true))
			{
				if (!string.IsNullOrEmpty(_textsWithTag) && element.tag != _textsWithTag) continue;
				element.m_paddingPixels = _paddingPixels;
			}
		}
	}
}
