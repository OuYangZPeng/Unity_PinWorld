using Gameplay.Objects;
using UnityEngine;

namespace Gameplay.Scenes
{
	public class TogetherBirdHouseController : MonoBehaviour
	{
		[SerializeField]
		private ObjectPart _doorSign;

		[SerializeField]
		private DoorObjectAnimator _doorObjectAnimator;

		private HintSystem _hintSystem;

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnStartHint(ObjectsPanel.DragInfo dragInfo)
		{
		}
	}
}
