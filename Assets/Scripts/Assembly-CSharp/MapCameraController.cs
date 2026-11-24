using Gameplay.GameInput;
using UI;
using UnityEngine;

public class MapCameraController : MonoBehaviour
{

	private GameInputController _gameInputController;

	private ActiveScreenController _activeScreenController;

	private Vector2 _prevMousePos;

	private Vector2 _pointerDownPosition;

	private bool _clickProcessing;

	private SimulationMode _storedSimulationMode;

	private float _storedFixedDT;

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void Update()
	{
	}

	private void UpdateClick()
	{
	}

	private bool DisabledInputByScreen()
	{
		return false;
	}
}
