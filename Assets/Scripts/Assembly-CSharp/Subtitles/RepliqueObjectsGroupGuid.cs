using Gameplay.Objects;
using UnityEngine;

namespace Subtitles
{
	[RequireComponent(typeof(CompoundObjectsEventsHandler))]
	public class RepliqueObjectsGroupGuid : GuidComponent
	{
		private CompoundObjectsEventsHandler _compoundObjectsEventsHandler;

		public CompoundObjectsEventsHandler m_compoundObjectsEventsHandler => null;
	}
}
