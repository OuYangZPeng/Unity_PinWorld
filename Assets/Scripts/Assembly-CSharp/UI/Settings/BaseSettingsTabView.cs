using System.Collections.Generic;
using GameInput;
using UI.Settings.SettingItems;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Settings
{
	public abstract class BaseSettingsTabView : MonoBehaviour
	{
		[SerializeField]
		private ScrollRect _scrollRect;

		[SerializeField]
		private SettingsScreenView _settingsScreen;

		[SerializeField]
		private GameObject _gamepadFirstSelectedItem;

		[SerializeField]
		private RectTransform _firstItem;

		[SerializeField]
		private RectTransform _lastItem;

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

		private static readonly List<BaseSettingItem> _SettingItemsTmp;

		private InputController _inputController;

		private GameObject _lastSelectedGameObject;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		public virtual void OnSetToDefaultClicked()
		{
		}

		private void Update()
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

		private static void ScrollToItem(ScrollRect scrollRect, RectTransform contentRect, RectTransform target, float moveLerp, float scale, bool needScrollDown)
		{
		}

		public void SetFocus(bool focus)
		{
		}
	}
}
