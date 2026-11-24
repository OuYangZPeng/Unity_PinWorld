using Data;

namespace Gameplay
{
	public class ObjectPartPlaceHandler
	{
		public readonly Message<ObjectPart> m_onObjectBeforePlace;

		public readonly Message<NestingLevelManager.ItemPair, ObjectPart> m_onObjectPlaced;

		public readonly Message<NestingLevelManager.ItemPair, ObjectPart> m_onLateObjectPlaced;

		public readonly Message<NestingLevelManager.ItemPair, ObjectPart> m_onObjectPlacedByPlayer;

		public readonly SingleChannelValueBoolOr m_autoPlacing;

		public readonly SingleChannelValueBoolOr m_debugPlacing;

		public bool m_totalAutoPlacing => false;
	}
}
