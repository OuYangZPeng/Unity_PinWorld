using Gameplay.Scenes;
using UnityEngine.UI;

namespace UI.Diary
{
	public class DiaryLorPage : BaseDiaryPage
	{
		public Image m_titleImage;

		[RequiredField]
		public LevelInfo m_openAfterCompleteLevel;
	}
}
