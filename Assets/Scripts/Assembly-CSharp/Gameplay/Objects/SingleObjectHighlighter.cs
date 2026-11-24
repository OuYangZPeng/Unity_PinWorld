using UnityEngine;

namespace Gameplay.Objects
{
	[RequireComponent(typeof(ObjectPart))]
	public class SingleObjectHighlighter : BaseObjectHighlighter
	{
		private ObjectPart _objectPart;

		private static readonly ObjectPart[] _SingleObjectPart;

		private void Awake()
		{
		}

		private void OnDestroy()
		{
		}

		private void OnObjectPlaced(ObjectPart objectPart, bool playWithSoundAndAnim)
		{
		}

		public void ManualActivate()
		{
		}
	}
}
