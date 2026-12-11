#if PINWORLD_ENABLE_FEEDBACK_SDK
using AeLa.EasyFeedback;
using Rewired;
using UnityEngine;

namespace BugReport
{
	public class SystemInfoCollector : FormElement
	{
		[SerializeField]
		private int _systemOrder;

		[SerializeField]
		private int _additionalOrder;

		[SerializeField]
		private int _displayOrder;

		[SerializeField]
		private int _graphicsOrder;

		[SerializeField]
		private int _gamepadsOrder;

		protected override void FormClosed()
		{
		}

		protected override void FormOpened()
		{
		}

		private ReportSection GetOrCreateReportSection(string sectionName, int sortOrder = 0)
		{
			return null;
		}

		protected override void FormSubmitted()
		{
		}

		private void CollectSystem(ReportSection report)
		{
		}

		private void CollectAdditional(ReportSection report)
		{
		}

		private void CollectDisplay(ReportSection report)
		{
		}

		private void CollectGraphics(ReportSection report)
		{
		}

		private void CollectGamepads(ReportSection report)
		{
		}

		private string GetJoystickType(Joystick joystick)
		{
			return null;
		}
	}
}
#endif
