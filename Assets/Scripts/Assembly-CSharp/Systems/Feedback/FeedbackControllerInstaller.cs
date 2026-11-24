using UnityEngine;

namespace Systems.Feedback
{
	[CreateAssetMenu(fileName = "FeedbackControllerInstaller", menuName = "Installers/FeedbackControllerInstaller", order = 0)]
	public class FeedbackControllerInstaller : ScriptableObject
	{
		[SerializeField]
		private FeedbackSettings _feedbackSettings;

		public void InstallBindings()
		{
		}
	}
}
