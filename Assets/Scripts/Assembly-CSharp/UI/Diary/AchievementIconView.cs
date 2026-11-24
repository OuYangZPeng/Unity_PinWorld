using UnityEngine;
using UnityEngine.UI;

namespace UI.Diary
{
	[RequireComponent(typeof(Image))]
	public class AchievementIconView : MonoBehaviour
	{
		public UnityEngine.Sprite m_locked;

		public UnityEngine.Sprite m_unlocked;

		private Image _image;

		public void SetIsUnlocked(bool isUnlocked)
		{
		}
	}
}
