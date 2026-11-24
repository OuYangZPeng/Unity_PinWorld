using UnityEngine;
using UnityEngine.Events;

namespace Gameplay.Scenes
{
	public class ObjectProgressHandlerBool : MonoBehaviour
	{
		[SerializeField]
		private string _saveKey;

		[SerializeField]
		private UnityEvent _onProgressCompletedAtStart;

		[SerializeField]
		private UnityEvent _onProgressNotCompletedAtStart;

		private LevelProgressController _levelProgressController;

		private void Awake()
		{
		}

		public void Complete()
		{
		}
	}
}
