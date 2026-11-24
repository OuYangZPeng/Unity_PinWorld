public abstract class BaseCanvasMiniGame : BaseMiniGame
{
	protected enum State
	{
		Disabled = 0,
		Solving = 1,
		Completed = 2
	}

	protected readonly EnumStateMachine<State> m_state;

	private void OnEnable()
	{
	}

	public override void Activate()
	{
	}

	protected virtual void OnDestroy()
	{
	}

	protected override void Complete()
	{
	}
}
