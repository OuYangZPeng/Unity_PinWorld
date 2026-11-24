using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class LakeFireplaceObjectPartClickHandler : MonoBehaviour, IClickableObject
	{
		private LakeFireplaceDayNightSwitcher _lakeFireplaceDayNightSwitcher;

		public GameObject m_gameObject => null;

		public void Init(LakeFireplaceDayNightSwitcher lakeFireplaceDayNightSwitcher)
		{
		}

		public void Click()
		{
		}

		public bool CanClick()
		{
			return false;
		}
	}
}
