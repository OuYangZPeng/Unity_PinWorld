using UnityEngine;

public class MiniGameStarter : MonoBehaviour
{
	public enum State
	{
		Disabled = 0,
		CameraMovingIn = 1,
		Solving = 2,
		CameraMovingOut = 3,
		Completed = 4
	}

	public enum CameraTweenType
	{
		Disabled = 0,
		TweenIn = 1,
		TweenInOut = 2
	}

	public readonly Message m_onComplete;

	public readonly EnumStateMachine<State> m_state;

	[RequiredField]
	[SerializeField]
	private BaseMiniGame _game;

	[SerializeField]
	private CameraTweenType _tweenType;

	[SerializeField]
	private Transform _cameraPos;

	[SerializeField]
	private Transform _cameraLook;

	[SerializeField]
	private CurveScriptableObject _cameraMoveCurve;

	private GameCameraController _camera;

	private bool _cameraMovingStarted;

	private Vector3 _savedTargetLook;

	private Vector3 _savedTargetPos;

	public bool m_isActive => false;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	public void Activate()
	{
	}

	private void Update()
	{
	}

	private void StartSolving()
	{
	}

	private void OnGameComplete()
	{
	}
}
