using System;
using Common;
using Configs;
using Gameplay.GameInput;
using Gameplay.Objects;
using UnityEngine;

namespace Gameplay
{
	public class CursorHoverController : IInitializable, ITickable, IDisposable
	{
		public readonly Message<Texture2D, Vector2> m_onCursorTextureChanged;

		private ProjectConfig _projectConfig;

		private ObjectsPanel _objectsPanel;

		private ObjectPartPlaceHandler _objectPartPlaceHandler;

		private GameInputController _gameInputController;

		private CursorHoverSettings _cursorHoverSettings;

		private CursorFramesConfig _cursorConfig;

		private int _currentFrame;

		private float _timeToNextFrame;

		private int _exceptionCount;

		private NestingObject _nestingObject;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private int _lastDragFrame;

		private float _lastDragTime;

		private GameSettings _gameSettings;

		private int _cursorVariantIndex;

		private CursorFramesConfig.CursorFramesVariant _cursorVariant;

		public void Initialize()
		{
		}

		public void Dispose()
		{
		}

		private void OnCursorColorModeChanged(int index)
		{
		}

		private void OnDragStateChanged(BaseObjectsPanel.State prevState, BaseObjectsPanel.State newState)
		{
		}

		private void OnObjectPlacedByPlayer(NestingLevelManager.ItemPair itemPair, ObjectPart objectPart)
		{
		}

		private void ResetDragEndTimer()
		{
		}

		private bool CanPlayHoverVibration()
		{
			return false;
		}

		private void OnCurrentObjectAnimatorChanged(BaseObjectAnimator objectAnimator)
		{
		}

		private void OnCurrentClickableObjectChanged(IClickableObject clickableObject)
		{
		}

		private void OnCurrentNestingObjectChanged(NestingObject nestingObject)
		{
		}

		private void OnCurrentUIObjectChanged(GameObject uiGameObject)
		{
		}

		private void OnIsDraggingChanged(bool isDragging)
		{
		}

		private void ChangeCursor(CursorFramesConfig cursorConfig)
		{
		}

		private void OnAnyChanged()
		{
		}

		public void Tick()
		{
		}

		public void SetCursor(Texture2D texture, Vector2 hotspot)
		{
		}
	}
}
