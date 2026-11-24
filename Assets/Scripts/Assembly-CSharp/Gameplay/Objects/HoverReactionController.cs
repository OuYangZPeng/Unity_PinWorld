using System;
using GameInput;
using UnityEngine;

namespace Gameplay.Objects
{
	public class HoverReactionController
	{
		[Serializable]
		public class Settings
		{
			[Tooltip("Как долго нужно водить курсором чтобы началось взаимодействие")]
			public float m_hoverReactionTime;

			[Tooltip("Как часто реакция может срабатывать")]
			public Vector2 m_hoverReactionCooldown;

			[Tooltip("Параметр определяет как долго можно увести курсор куда-то и вернуться на объект чтобы продолжить взаимодействие")]
			public float m_maxInterruptTime;
		}

		private float _hoverDuration;

		private float _lastHoverTime;

		private float _nextAvailableReactionTime;

		private Vector2 _lastHoverCursorPos;

		private readonly InputController _inputController;

		private readonly Settings _settings;

		private readonly Action _startReaction;

		public HoverReactionController(Settings hoverReactionSettings, Action startReaction)
		{
		}

		public void Update()
		{
		}
	}
}
