namespace Gameplay.Objects
{
	public class CommonHintHandler : BaseHintHandler
	{
		public DoorObjectAnimator[] m_checkAnyDoorsPlacedForEnable;

		public ObjectPart[] m_objectsMustBePlaced;

		public DoorObjectAnimator[] m_openDoorsOnHint;

		public DoorObjectAnimator[] m_closeDoorsOnHint;

		public override bool CanHint()
		{
			return false;
		}

		public override void OnHint()
		{
		}
	}
}
