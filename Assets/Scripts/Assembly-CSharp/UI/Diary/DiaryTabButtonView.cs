using UnityEngine;
using UnityEngine.UI;

namespace UI.Diary
{
	public class DiaryTabButtonView : MonoBehaviour
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private Button _button;

		private static readonly int IS_ACTIVE;

		private bool _active;

		public Button m_button => null;

		private void OnEnable()
		{
		}

		public void SetActiveState(bool active)
		{
		}

		private void UpdateActiveState()
		{
		}
	}
}
