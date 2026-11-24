namespace GameplayPhysics
{
	public interface ICopyTransform
	{
		int m_hierarchyDepth { get; }

		void UpdateTransform();
	}
}
