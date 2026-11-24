using System.Collections;
using UnityEngine;

namespace UI
{
	public abstract class BaseLogoView : MonoBehaviour
	{
		public abstract CanvasGroup m_canvasGroup { get; }

		public abstract IEnumerator ShowProcess();
	}
}
