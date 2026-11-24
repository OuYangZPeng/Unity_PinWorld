using System;
using Gameplay.Scenes;
using UnityEngine;
using UnityEngine.UI;

namespace UI.Map
{
	public class MapCheats : MonoBehaviour
	{
		[Serializable]
		public class CheatButtonInfo
		{
			public Button m_button;

			public GameLevelInfo m_levelInfo;
		}

		[SerializeField]
		private MapView _mapView;

		[SerializeField]
		private GameObject _content;

		[SerializeField]
		private bool _showAlways;

		[SerializeField]
		private Button _unlockNextLevelButton;

		[SerializeField]
		private Button _unlockAllLevelsButton;

		[SerializeField]
		private CheatButtonInfo[] _levelButtons;

		private bool _showed;

		private void Awake()
		{
		}

		private void OnEnable()
		{
		}

		public void Show()
		{
		}

		public void Hide()
		{
		}

		private void Update()
		{
		}

		public void UnlockNextLevel()
		{
		}

		public void UnlockAllLevels()
		{
		}
	}
}
