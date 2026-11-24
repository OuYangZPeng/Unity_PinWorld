using UI;
using UnityEngine;

namespace Gameplay.Scenes
{
	[RequireComponent(typeof(Canvas))]
	public class LastSceneCompletedView : MonoBehaviour
	{
		public SceneField m_nextScene;

		[RequiredField]
		[SerializeField]
		private SimpleFadeImage _fadeImage;

		public readonly Message<string> m_onBeforeLoadScene;

		private bool _showed;

		private void Awake()
		{
		}

		public void Show()
		{
		}

		public void OnMenuClick()
		{
		}

		private void OnFadeCompleted()
		{
		}
	}
}
