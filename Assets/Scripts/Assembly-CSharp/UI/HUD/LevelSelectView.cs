using System.Collections.Generic;
using Gameplay.Scenes;
using TMPro;
using UnityEngine;
using UnityEngine.Playables;
using UnityEngine.Serialization;
using UnityEngine.UI;

namespace UI.HUD
{
	public class LevelSelectView : MonoBehaviour
	{
		private struct ImageInfo
		{
			public readonly Image m_image;

			public readonly RectTransform m_transform;

			public ImageInfo(Image image, RectTransform rectTransform)
			{
				m_image = null;
				m_transform = null;
			}
		}

		[SerializeField]
		private GameLevelsList _gameLevelsList;

		[SerializeField]
		private Button _prevButton;

		[SerializeField]
		private Button _nextButton;

		[SerializeField]
		private Button _playButton;

		[SerializeField]
		private GameObject _completedObject;

		[SerializeField]
		private GameObject _starObject;

		[SerializeField]
		private TextMeshProUGUI _currentObjectsCountText;

		[SerializeField]
		private TextMeshProUGUI _maxObjectsCountText;

		[SerializeField]
		private PlayableDirector _playDirector;

		[SerializeField]
		private RectTransform _prevPrevImageRect;

		[SerializeField]
		private RectTransform _prevImageRect;

		[SerializeField]
		private RectTransform _centerImageRect;

		[SerializeField]
		private RectTransform _nextImageRect;

		[SerializeField]
		private RectTransform _nextNextImageRect;

		[Range(0f, 59.999f)]
		[SerializeField]
		private float _moveLerp;

		[FormerlySerializedAs("_alphaPow")]
		[FormerlySerializedAs("_lerpPow")]
		[Range(0.01f, 10f)]
		[SerializeField]
		private float _alphaLerpPow;

		[SerializeField]
		private bool _manualLerp;

		[Range(0f, 0.9999f)]
		[SerializeField]
		private float _currentLerp;

		private ProgressManager _progressManager;

		private readonly Dictionary<string, LevelData> _levelDataMap;

		private int _currentIndex;

		private int _maxIndex;

		private int _maxVisibleIndex;

		private GameLevelInfo _selectedGameLevelInfo;

		[Range(0f, 5f)]
		[SerializeField]
		private float _position;

		[SerializeField]
		private int _targetPosition;

		private readonly List<ImageInfo> _images;

		private void Start()
		{
		}

		private void CreateImages()
		{
		}

		private LevelData GetLevelDataByIndex(int index)
		{
			return null;
		}

		private void FillDataInfo()
		{
		}

		public void OnPrevClick()
		{
		}

		public void OnNextClick()
		{
		}

		private void OnPlayClick()
		{
		}

		public void LoadLevel()
		{
		}

		private void Update()
		{
		}

		private void UpdatePosition()
		{
		}

		private void HideAfter(int i)
		{
		}

		private void HideBefore(int i)
		{
		}

		private void UpdateImages()
		{
		}

		private void CopyTransform(RectTransform dst, RectTransform srcLeft, RectTransform srcRight, float lerp)
		{
		}

		private Rect CalcAnchorRect(RectTransform target, RectTransform parent)
		{
			return default;
		}

		private Rect LerpRect(Rect a, Rect b, float value)
		{
			return default;
		}

		private void SetIndex(int index)
		{
		}

		private void OnValidate()
		{
		}
	}
}
