using GameInput;
using UnityEngine;
using UnityEngine.UI;

namespace UI.HUD
{
	public abstract class BaseBonusContentPanelView : MonoBehaviour
	{
		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private BonusContentScreenView _settingsScreen;

		[SerializeField]
		protected GameObject _gamepadFirstSelectedItem;

		[SerializeField]
		protected RectTransform _firstItem;

		[SerializeField]
		protected RectTransform _lastItem;

		[SerializeField]
		private RectTransform _scrollRectContainer;

		[SerializeField]
		private Image _topGlow;

		[SerializeField]
		private Image _bottomGlow;

		[Min(0.01f)]
		[SerializeField]
		private float _glowAlphaSpeed;

		[Min(0.01f)]
		[SerializeField]
		private float _scrollToItemLerp;

		private ActiveScreenController _activeScreenController;

		private static readonly Vector3[] _ItemCorners;

		private static readonly Vector3[] _ContainerCorners;

		private InputController _inputController;

		private GameObject _lastSelectedGameObject;

		protected virtual void Awake()
		{
		}

		protected virtual void OnEnable()
		{
		}

		protected virtual void OnDisable()
		{
		}

		protected virtual void Update()
		{
		}

		private void SelectFirstItem(bool forceReset)
		{
		}

		private static bool IsAboveContainer(RectTransform item)
		{
			return false;
		}

		private static bool IsBelowContainer(RectTransform item)
		{
			return false;
		}

		private static bool IsVisible(RectTransform item, float scale, out bool needScrollDown)
		{
			needScrollDown = default;
			return false;
		}

		public void ImmediateScrollToSelectedItem()
		{
		}

		private static void ScrollToItem(ScrollRect scrollRect, RectTransform contentRect, RectTransform target, float moveLerp, float scale, bool needScrollDown)
		{
		}

		private static void ImmediateScrollToItem(ScrollRect scrollRect, RectTransform contentRect, RectTransform target, float scale, bool needScrollDown)
		{
		}

		public void SetFocus(bool focus)
		{
		}
	}
}
