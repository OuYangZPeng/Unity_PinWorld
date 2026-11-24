using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes.Village
{
	public class CazaGooseAnimSync : MonoBehaviour
	{
		[SerializeField]
		private AnimatedBaseObjectAnimator _cazaObjectAnimator;

		[SerializeField]
		private AnimatedBaseObjectAnimator _gooseObjectAnimator;

		[SerializeField]
		private int _gooseTapAnimationIndex;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnCazaObjectTap()
		{
		}

		public void ManualPlayGooseAnim()
		{
		}
	}
}
