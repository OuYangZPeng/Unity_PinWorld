using UnityEngine;

public class CameraTargetUpdater : MonoBehaviour
{

	private GameCameraController _cameraController;

	private LevelSwitcher _levelSwitcher;

	private NestingLevelManager _levelManager;

	private ObjectSelection _objectSelection;

	private Vector3 _cachedCameraLookPos;

	private Vector3 _cachedCameraPos;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnBeforeLevelSwitch(ObjectPart part, NestingLevelManager.NestingInfo currentNesting)
	{
	}

	private void Cache()
	{
	}

	private void Restore(ObjectPart part)
	{
	}

	private void OnLevelSwitch(NestingObject nestingObject, NestingLevelManager.NestingInfo currentNesting)
	{
	}
}
