using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Backpack
{
	public class BackpackRefrigeratorClickHandler : MonoBehaviour, IClickableObject
	{
		[SerializeField]
		private Animator _animator;

		[SerializeField]
		private string _shakeTriggerName;

		[SerializeField]
		private ObjectPart _doorObjectPart;

		[SerializeField]
		private ObjectPart _bodyObjectPart;

		public GameObject m_gameObject => null;

		public void Click()
		{
		}

		public bool CanClick()
		{
			return false;
		}
	}
}
