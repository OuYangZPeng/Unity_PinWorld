#if PINWORLD_ENABLE_FEEDBACK_SDK
using System;
using AeLa.EasyFeedback;
using UnityEngine;

namespace BugReport
{
	public class CategoryAuto : FormElement
	{
		[SerializeField]
		private string _categoryBugs;

		[SerializeField]
		private string _categoryBugsWithException;

		[SerializeField]
		private string _categoryAuto;

		[SerializeField]
		private DebugLogCollector _debugLogCollector;

		private string _idBugs;

		private string _idBugsWithException;

		private string _idAuto;

		[NonSerialized]
		public bool m_autoSubmitting;

		public override void Awake()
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
	}
}
#endif
