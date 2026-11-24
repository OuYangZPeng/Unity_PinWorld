using Systems;
using Gameplay;
using TMPro;
using UnityEngine;

namespace UI.HUD
{
	public class ObjectCountView : MonoBehaviour
	{
		[SerializeField]
		private CanvasGroup _canvasGroup;

		[SerializeField]
		private TextMeshProUGUI _countText;

		[SerializeField]
		private float _fadeDuration;

		private LevelCompleteHandler _levelCompleteHandler;

		private LevelSwitcher _levelSwitcher;

		private NestingLevelManager _levelManager;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private int _count;

		private Cheats _cheats;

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

		private void OnPlacedObjectPart(NestingLevelManager.NestingObjectParts arg1, ObjectPart arg2)
		{
		}

		private void OnNestingLevelSwitched(NestingObject nestingObject, NestingLevelManager.NestingInfo nestingInfo)
		{
		}

		private void UpdateText()
		{
		}

		private void Update()
		{
		}

		private int GetNonPlacedCount()
		{
			return 0;
		}

		private void OnDeactivateUIChanged(bool deactivateUI)
		{
		}
	}
}
