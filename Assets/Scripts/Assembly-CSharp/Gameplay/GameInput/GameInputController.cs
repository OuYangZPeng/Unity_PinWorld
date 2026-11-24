using Common;
using GameInput;
using Gameplay.Objects;
using Gameplay.Placing;
using Steam;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Gameplay.GameInput
{
	public class GameInputController : MonoBehaviour
	{
		public readonly Message m_anyChanged;

		[SerializeField]
		private LayerMask _uiBlockLayer;

		[SerializeField]
		public Camera m_camera;

		[SerializeField]
		private TapEffectBehaviour _defaultTapEffectBehaviour;

		[Range(0f, 2f)]
		public float m_rayRadius;

		public LayerMask m_raycastMask;

		[Min(0f)]
		public float m_tapEffectScale;

		private ObjectsPanel _objectsPanel;

		private NestingLevelManager _levelManager;

		private LevelSwitcher _levelSwitcher;

		private ObjectSelection _objectSelection;

		private GameCameraController _gameCameraController;

		private RaycastHit _lastHitInfo;

		private InputController _inputController;

		public readonly HandledValue<bool> m_isDragging;

		public readonly HandledValue<GameObject> m_uiObject;

		public readonly HandledValue<Collider> m_currentColliderUnderMouse;

		public readonly HandledValue<ObjectPart> m_currentObjectPart;

		public readonly HandledValue<IDraggableCloneObject> m_draggableCloneObject;

		public readonly HandledValue<IClickableObject> m_currentClickableObject;

		public readonly HandledValue<NestingObject> m_currentNestingObject;

		public readonly HandledValue<BaseObjectAnimator> m_currentObjectAnimator;

		public readonly HandledValue<TapEffectBehaviour> m_currentTapEffectBehaviour;

		public readonly HandledValue<ObjectFocusCamera> m_currentFocusObject;

		private SteamManager _steamManager;

		public RaycastHit m_lastHitInfo => default;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public bool IsDragging()
		{
			return false;
		}

		public bool IsObjectUnderCursor(Vector2 mousePosition)
		{
			return false;
		}

		public bool IsCollectableObjectUnderCursor()
		{
			return false;
		}

		public bool CheckMouseOverUI(Vector2 mousePosition)
		{
			return false;
		}

		public bool CheckMouseOverPanel(Vector2 mousePosition)
		{
			return false;
		}

		public RaycastResult RaycastUI(Vector2 mousePosition)
		{
			return default;
		}

		private void GetObjectByCollider(ref Collider currentCollider, out IClickableObject refClickableObject, out NestingObject refNestingObject, out BaseObjectAnimator refObjectAnimator, out TapEffectBehaviour refTapEffectBehaviour, out ObjectFocusCamera refFocusObject, out ObjectPart refObjectPart, out IDraggableCloneObject draggableCloneObject)
		{
			refClickableObject = null;
			refNestingObject = null;
			refObjectAnimator = null;
			refTapEffectBehaviour = null;
			refFocusObject = null;
			refObjectPart = null;
			draggableCloneObject = null;
		}

		private bool CheckIsDraggableObjectInCurrentGroup(IDraggableCloneObject draggableCloneObject)
		{
			return false;
		}

		public void ClickProcess(Vector2 pointerPosition, bool dragging)
		{
		}

		public static int GetComponentInParent<T>(Transform t, out T res, int count = 0)
		{
			res = default;
			return 0;
		}

		public static int GetObjectPartWithFocus(NestingLevelManager.NestingInfo currentNestingLevel, Transform t, out ObjectPart res, int count = 0)
		{
			res = null;
			return 0;
		}

		private IDraggableCloneObject GetNearDraggableObject(float maxRayDistance, out Collider hitCollider)
		{
			hitCollider = null;
			return null;
		}

		private NestingLevelManager.ItemPair.DraggableObjectInfo SearchNearObjectByCursor(Vector2 cursorPos, float maxRayDistance, NestingLevelManager.ObjectsGroup currentGroup, out Vector3 snapPos, out Collider hitCollider)
		{
			snapPos = default;
			hitCollider = null;
			return null;
		}

		private int GetNearLevitationOrGravitationObjectBySnapPoint(ref Vector3 snapPos, ref Collider hitCollider, NestingLevelManager.ItemPair itemPair, Vector3 camPos, float sqrColliderDist, int levitationIndex, float snapRadiusScale, Ray ray, int i, ref float minSqrRayLength, ref float minSqrDistance, ref NestingLevelManager.ItemPair.DraggableObjectInfo result)
		{
			return 0;
		}

		private IDraggableCloneObject GetObjectUnderCursor(Vector2 cursorPos)
		{
			return null;
		}
	}
}
