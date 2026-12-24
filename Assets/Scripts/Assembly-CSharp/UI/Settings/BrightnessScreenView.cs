using GameInput;
using UI.Settings.SettingItems;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.Settings
{
	public class BrightnessScreenView : BaseScreenView
	{
		private static readonly int EXPOSURE;

		[SerializeField]
		private Button _applyButton;

		[FormerlySerializedAs("_isApplyButton")]
		[SerializeField]
		private bool _isStartScreen;

		[SerializeField]
		private Image _imageLeft;

		[SerializeField]
		private Image _imageMiddle;

		[SerializeField]
		private Image _imageRight;

		[SerializeField]
		private BrightnessSettingItem _brightnessSettingItem;

		private LocalGameSettings _gameSettings;

		private Material _leftMat;

		private Material _middleMat;

		private Material _rightMat;

		private bool _materialsInitialized;

		public BrightnessSettingItem m_brightnessSettingItem => null;

		protected override bool m_autoActivateMenuInput => false;

		public override bool m_autoDisableCamera => false;

		protected override void Awake()
		{
			if (gameObject.scene.name != "BrightnessAdjustScene") return;
			EnsureEventSystem();
			EnsureRuntimeContinueButton();
			_applyButton.onClick.RemoveListener(OnApplyClick);
			_applyButton.onClick.AddListener(OnApplyClick);
			for (var t = _applyButton.transform; t != null; t = t.parent) t.gameObject.SetActive(true);
			_applyButton.interactable = true;
			PinWorldEntryLabels.SetButtonLabel(_applyButton.gameObject, "Continue");
		}

		private void EnsureRuntimeContinueButton()
		{
			if (_applyButton == null || _applyButton.gameObject.name != "ContinueButton")
			{
				var existing = GameObject.Find("ContinueButton");
				if (existing == null)
				{
					var canvas = GetComponentInParent<Canvas>();
					if (canvas == null) canvas = Object.FindObjectOfType<Canvas>();
					if (canvas == null) throw new System.InvalidOperationException("Brightness Canvas missing.");
					existing = new GameObject("ContinueButton", typeof(RectTransform));
					existing.transform.SetParent(canvas.transform, false);
				}
				_applyButton = existing.GetComponent<Button>();
				if (_applyButton == null) _applyButton = existing.AddComponent<Button>();
			}

			var rect = (RectTransform)_applyButton.transform;
			rect.anchorMin = new Vector2(0.72f, 0.06f);
			rect.anchorMax = new Vector2(0.96f, 0.18f);
			rect.offsetMin = Vector2.zero;
			rect.offsetMax = Vector2.zero;
			var image = _applyButton.GetComponent<Image>();
			if (image == null) image = _applyButton.gameObject.AddComponent<Image>();
			image.color = new Color(0.12f, 0.21f, 0.26f, 1f);
			image.raycastTarget = true;
			_applyButton.targetGraphic = image;
			var group = _applyButton.GetComponent<CanvasGroup>();
			if (group == null) group = _applyButton.gameObject.AddComponent<CanvasGroup>();
			group.alpha = 1f;
			group.interactable = true;
			group.blocksRaycasts = true;
			var buttonCanvas = _applyButton.GetComponentInParent<Canvas>();
			if (buttonCanvas != null && buttonCanvas.GetComponent<GraphicRaycaster>() == null) buttonCanvas.gameObject.AddComponent<GraphicRaycaster>();
			Debug.Log("[PinWorld Verification] Brightness runtime Continue ready: Button/Image/CanvasGroup/raycast");
		}

		private static void EnsureEventSystem()
		{
			var eventSystem = EventSystem.current;
			if (eventSystem == null) eventSystem = Object.FindObjectOfType<EventSystem>();
			if (eventSystem == null)
			{
				var go = new GameObject("EventSystem");
				eventSystem = go.AddComponent<EventSystem>();
				go.AddComponent<StandaloneInputModule>();
			}
			else if (eventSystem.GetComponent<StandaloneInputModule>() == null && eventSystem.GetComponent<BaseInputModule>() == null)
			{
				eventSystem.gameObject.AddComponent<StandaloneInputModule>();
			}
			EventSystem.current = eventSystem;
			var canvas = eventSystem == null ? null : Object.FindObjectOfType<Canvas>();
			if (canvas != null && canvas.GetComponent<GraphicRaycaster>() == null) canvas.gameObject.AddComponent<GraphicRaycaster>();
		}

		private void InitMaterials()
		{
		}

		protected override void OnEnable()
		{
		}

		protected override void OnDisable()
		{
		}

		private void OnBrightnessChanged(float exposure)
		{
		}

		public void OnApplyClick()
		{
			PinWorldEntryFlow.OpenMenu();
		}

		public override void Hide()
		{
		}

		public override void UpdateBackPressed(InputController inputController)
		{
		}

		private bool CheckApplyPressed(InputController inputController)
		{
			return false;
		}

		public void ResetToDefault()
		{
		}

		public override bool CanTogglePause()
		{
			return false;
		}
	}
}
