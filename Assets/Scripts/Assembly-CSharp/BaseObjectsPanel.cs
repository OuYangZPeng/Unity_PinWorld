using System.Collections.Generic;
using Configs;
using Data;
using Gameplay;
using UI.HUD.SnapMagnetic;
using UnityCommon;
using UnityEngine;

public abstract class BaseObjectsPanel : MonoBehaviour
{
	public class AutoPlaceInfo
	{
		public NestingLevelManager.ItemPair m_itemPair;

		public float m_autoPlaceInterval;

		public readonly List<ManualCoroutine> m_removeObjectsCoroutines;

		public ObjectPart m_lastObjectPart;

		public AutoPlaceInfo(NestingLevelManager.ItemPair itemPair, float autoPlaceInterval)
		{
		}
	}

	public abstract class BaseCancelDragInfo
	{
		public NestingLevelManager.ItemPair m_dragItem;

		public NestingLevelManager.ItemPair.DraggableObjectInfo m_draggableObjectInfo;

		public IDraggableCloneObject GetDraggableCloneObject()
		{
			return null;
		}
	}

	public enum State
	{
		Idle = 0,
		ClickHandling = 1,
		Dragging = 2
	}

	[SerializeField]
	protected BaseSnapMagneticSettings _snapMagneticSettings;

	[Min(0f)]
	[SerializeField]
	protected float _autoPlaceInterval;

	protected NestingLevelManager.CurrentNestingGroups _currentElements;

	protected readonly EnumStateMachine<State> _state;

	public readonly SingleChannelValueBoolAnd m_clickEnabled;

	public readonly Message<NestingLevelManager.ItemPair> m_onItemAdded;

	protected ObjectPartPlaceHandler _objectPartPlaceHandler;

	protected ProjectConfig _projectConfig;

	protected BaseSnapMagneticController _snapController;

	protected readonly List<AutoPlaceInfo> _autoPlaceInfos;

	protected readonly ManualCoroutineRunner _coroutineRunner;

	protected ManualCoroutine _removeObjectsCoroutine;

	public float m_autoPlaceInterval => 0f;

	public NestingLevelManager.CurrentNestingGroups m_currentElements => null;

	public IReadOnlyEnumStateMashine<State> m_state => null;

	public abstract NestingLevelManager.ItemPair m_currentDragItem { get; }

	public abstract IReadOnlyList<BaseCancelDragInfo> m_cancelDragInfos { get; }

	public abstract int m_currentDragCloneIndex { get; }

	public abstract NestingLevelManager.ItemPair.DraggableObjectInfo m_draggableObjectInfo { get; }

	public abstract bool m_isEmpty { get; }

	public virtual bool m_isVisible => false;

	public abstract bool IsDragging();

	public abstract bool IsPointOverPanel(Vector2 mousePosition);

	public abstract bool IsObjectUnderCursor(Vector2 cursorPosition);

	public abstract bool ManualPlaceFirstCell(bool canPlaceCompoundObject);

	public abstract bool ManualPlacePanelItemByIndex(int index);

	public abstract bool AddOtherInGroup(ObjectPart objectPart);

	public abstract void AddObject(IDraggableCloneObject cloneInPanel, ObjectPart targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd, int insertIndex = -1);

	public abstract void AddNestingObject(NestingObject targetObject, bool forceCreateNewIsolation, bool addToCurrentIsolationGroup, bool isLazyAdd);

	public virtual void OnObjectsAdded()
	{
	}

	public abstract void SwitchLevel(NestingLevelManager.NestingInfo nestingInfo);

	public abstract void AddLevel(NestingLevelManager.NestingInfo nestingInfo);

	public abstract bool SelectObjectOnPanel(ObjectPart objectPart);

	public abstract NestingLevelManager.ItemPair AddOtherInGroupCurrent(ObjectPart objectPart);

	public abstract int GetPanelObjectIndexOnPanel(ObjectPart objectPart);

	public abstract void SetIndex(int index, bool forceSnapToIndex);

	public abstract void UpdateItemsLocalPosAndScale();

	public virtual void OnAnyObjectLockedChanged(bool lockedInPanel)
	{
	}

	protected bool IsPanelClickEnabled()
	{
		return false;
	}

	public void ForceCompleteCoroutine()
	{
	}

	protected void DeleteRemoveObjectsCoroutine()
	{
	}

	public void SetSnapMagneticSettings(BaseSnapMagneticSettings snapMagneticSettings)
	{
	}

	protected void RecreateSnapController()
	{
	}
}
