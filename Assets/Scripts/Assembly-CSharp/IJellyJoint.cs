public interface IJellyJoint
{
	bool m_enabled { get; }

	void Update();

	void SetAffectPower(float affectPower);
}
