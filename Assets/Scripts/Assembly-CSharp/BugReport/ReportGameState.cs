#if PINWORLD_ENABLE_FEEDBACK_SDK
using System.Text;
using AeLa.EasyFeedback;

namespace BugReport
{
	public class ReportGameState : FormElement
	{
		private readonly StringBuilder _otherData;

		public StringBuilder m_data => null;

		protected override void FormClosed()
		{
		}

		protected override void FormOpened()
		{
		}

		protected override void FormSubmitted()
		{
		}

		public void AddData(string data)
		{
		}

		public void AddData(StringBuilder sb)
		{
		}

		private void AddControllerData()
		{
		}
	}
}
#endif
