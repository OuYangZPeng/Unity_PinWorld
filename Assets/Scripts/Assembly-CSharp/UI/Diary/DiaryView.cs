using UnityEngine;

namespace UI.Diary
{
	public class DiaryView : MonoBehaviour
	{
		[SerializeField]
		private DiaryScreenView _diaryScreenView;

		public DiaryScreenView m_diaryScreenView => null;

		private void Awake()
		{
		}

		public void Show()
		{
		}

		public void Show(DiaryScreenView.DiaryTab tab, int pageIndex)
		{
		}
	}
}
