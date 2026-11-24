using System.Collections.Generic;
using Configs;
using Gameplay;
using Gameplay.Scenes;

using UnityEngine;

public abstract class BaseLevelObjectsLoader : MonoBehaviour
{
	[SerializeField]
	protected IsolationContainers _isolationContainers;

	protected LevelProgressController _levelProgressController;

	protected NestingLevelManager _levelManager;

	protected DemoBuildSettings _demoBuildSettings;

	protected ObjectsPanel _objectsPanel;

	protected readonly List<ObjectPart> _objectParts;

	private readonly List<GuidComponent> _guidComponents;

	private readonly List<GroupObjectsContainer> _objectsContainers;

	protected Transform _currentContainer;

	public IsolationContainers m_isolationContainers => null;

	public abstract bool m_randomizeElements { get; }

	public abstract System.Random m_random { get; }

	protected abstract void LoadIsolatedContainer(List<ObjectPart> isolationGroup, int level, ObjectPart ignorePart);

	protected void InitObjectsContainer(Transform objectsContainer)
	{
	}

	protected void LoadState(Transform objectsContainer, List<ObjectPart> objectParts)
	{
	}

	protected static bool CalcObjectCompoundRecursive(Transform t, int level, out bool isNotPlacedExists, ref List<CollectableObject> resCollectableObjects)
	{
		isNotPlacedExists = default;
		return false;
	}

	public virtual void AddLevelWithObjectPart(NestingLevelManager.NestingInfo nestingInfo, IsolationContainers isolationContainers = null)
	{
	}

	public void LoadObjectsIn(IsolationContainers containers, int level = 0, ObjectPart ignorePart = null)
	{
	}

	public void LoadObjectsIn(Transform container, int level = 0, ObjectPart ignorePart = null)
	{
	}

	public void SwitchLevel(NestingLevelManager.NestingInfo nestingInfo)
	{
	}

	protected void EnterToRootNestingObject()
	{
	}
}
