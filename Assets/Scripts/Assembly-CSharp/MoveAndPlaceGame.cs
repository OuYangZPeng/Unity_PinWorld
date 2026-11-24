using UnityEngine;

public class MoveAndPlaceGame : BaseMiniGame
{
	public enum State
	{
		Disabled = 0,
		Solving = 1,
		Snapping = 2,
		Completed = 3
	}

	[SerializeField]
	private Transform _movableObject;

	[SerializeField]
	private Transform _targetTransform;

	[SerializeField]
	private float _stayDistance;

	[SerializeField]
	private float _completeDelay;

	[SerializeField]
	private float _snapSpeed;

	private readonly EnumStateMachine<State> _state;

	private GameCameraController _camera;

	private float _stayDuration;

	private Vector3 _startPos;

	private Vector3 _pointerPosOffset;

	private bool _dragging;

	private void Awake()
	{
	}

	public override void Activate()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void StartSnapping()
	{
	}

	private bool CheckStayDistance()
	{
		return false;
	}

	private void UpdateMovingInput()
	{
	}
}
