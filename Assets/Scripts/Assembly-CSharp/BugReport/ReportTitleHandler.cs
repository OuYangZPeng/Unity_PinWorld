#if PINWORLD_ENABLE_FEEDBACK_SDK
using AeLa.EasyFeedback;
using TMPro;
using UnityEngine;

namespace BugReport
{
	public class ReportTitleHandler : FormElement
	{
		[SerializeField]
		private DebugLogCollector _debugLogCollector;

		[SerializeField]
		private TMP_InputField _detailInputField;

		protected override void FormClosed()
		{
		}

		protected override void FormOpened()
		{
		}

		protected override void FormSubmitted()
		{
		}

		private string GetAppVersion()
		{
			return null;
		}

		private int GetSceneIndex()
		{
			return 0;
		}

		private string GetUserId()
		{
			return null;
		}
	}
}
#endif
