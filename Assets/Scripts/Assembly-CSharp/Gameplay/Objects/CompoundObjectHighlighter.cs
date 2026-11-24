using UnityEngine;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(CompoundObjectsEventsHandler))]
	public class CompoundObjectHighlighter : BaseObjectHighlighter
	{
		[SerializeField]
		private bool _waveCenterOnLastObject;

		private CompoundObjectsEventsHandler _eventsHandler;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnAssemble(CompoundObjectsEventsHandler eventsHandler, ObjectPart lastPlacedObject, bool playWithSoundAndAnim)
		{
		}

		public void ManualActivate()
		{
		}

		public void ManualActivate(Vector3? waveCenter)
		{
		}
	}
}
