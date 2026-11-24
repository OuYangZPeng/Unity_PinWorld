using Gameplay.Objects;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
[RequireComponent(typeof(Animator))]
public sealed class FridgeDoorAlarm : MonoBehaviour
{
	private static readonly int IS_OPENED_PARAMETER;

	private static readonly int IS_ALARM_PARAMETER;

	[SerializeField]
	private AnimatorBehaviourHandler _openedStateHandler;

	[SerializeField]
	private BaseSoundSFX _alarmSFX;

	[SerializeField]
	[Min(0f)]
	private float _delayBeforeFirstBeep;

	[SerializeField]
	[Min(0.1f)]
	private float _repeatInterval;

	[SerializeField]
	private UnityEvent _onAlarmBeep;

	private Animator _animator;

	private bool _alarmTimerStarted;

	private bool _alarmAnimationStarted;

	private float _timeUntilNextBeep;

	private bool _isOpened;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnOpenedStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layer)
	{
	}

	private void OnOpenedStateExit(Animator animator, AnimatorStateInfo stateInfo, int layer)
	{
	}

	private void Update()
	{
	}

	private void PlayAlarmSFX()
	{
	}

	private void ResetAlarmTimer()
	{
	}
}
