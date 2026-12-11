#if PINWORLD_ENABLE_FEEDBACK_SDK
using System.Collections.Generic;
using System.Text;
using AeLa.EasyFeedback;
using UnityEngine;

namespace BugReport
{
	public class DebugLogCollector : FormElement
	{
		public bool m_infoStack;

		public bool m_warningStack;

		private bool _hasErrorOrException;

		private string _firstExceptionLog;

		private StringBuilder log;

		public readonly Message m_onException;

		private readonly Dictionary<string, int> _errorsCountMap;

		public bool m_hasErrorOrException => false;

		public string m_firstExceptionLog => null;

		public override void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		protected override void FormClosed()
		{
		}

		protected override void FormOpened()
		{
		}

		protected override void FormSubmitted()
		{
		}

		private void HandleLog(string logString, string stackTrace, LogType logType)
		{
		}
	}
}
#endif
