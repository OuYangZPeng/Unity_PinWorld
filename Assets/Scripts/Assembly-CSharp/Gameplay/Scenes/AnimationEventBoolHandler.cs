using UnityEngine;

namespace Gameplay.Scenes
{
	public class AnimationEventBoolHandler : MonoBehaviour
	{
		public readonly Message<bool> m_onValueChanged;

		[SerializeField]
		private bool _boolValue;

		public bool m_boolValue
		{
			get
			{
				return false;
			}
			set
			{
			}
		}

		public void SetBool(bool value)
		{
		}

		public void SetBoolTrue()
		{
		}

		public void SetBoolFalse()
		{
		}
	}
}
