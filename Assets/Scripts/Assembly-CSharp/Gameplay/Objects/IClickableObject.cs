using UnityEngine;

namespace Gameplay.Objects
{
	public interface IClickableObject
	{
		GameObject m_gameObject { get; }

		void Click();

		bool CanClick();
	}
}
