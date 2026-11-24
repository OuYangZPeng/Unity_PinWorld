using System.Collections.Generic;
using Gameplay;
using Gameplay.ObjectsLoaders;

using UnityEngine;
using Utilities.ExecutionOrderControl.Attributes;

[ExecuteBefore(typeof(ObjectPlacementController))]
public class LevelObjectsLoader : BaseLevelObjectsLoader
{
	[SerializeField]
	private bool _randomizeElements;

	[SerializeField]
	private int _manualRandomSeed;

	private readonly List<Renderer> _renderers;

	private readonly Dictionary<int, ObjectPart> _groupsDict;

	private int _randomSeed;

	private System.Random _random;

	private BaseObjectsLoaderRandomizer _customObjectsLoaderRandomizer;

	private readonly Dictionary<ObjectPart, LevitationObject> _levitationObjectsDict;

	private readonly List<LevitationObject> _levitationObjects;

	private readonly Dictionary<ObjectPart, GravitationObject> _draggableObjectsDict;

	private readonly List<GravitationObject> _gravitationObjects;

	private readonly Dictionary<int, GravitationObject> _draggableObjectByGroupDict;

	private readonly List<BasePostLoadStateHandler> _postLoadStateHandlers;

	public override bool m_randomizeElements => false;

	public override System.Random m_random => null;

	private void Awake()
	{
	}

	private void InitRandomSeed()
	{
	}

	private void InitChildCompounds(List<ObjectPart> objectParts)
	{
	}

	private void PostLoadState(Transform root)
	{
	}

	protected override void LoadIsolatedContainer(List<ObjectPart> isolationGroup, int level, ObjectPart ignorePart)
	{
	}

	public override void AddLevelWithObjectPart(NestingLevelManager.NestingInfo nestingInfo, IsolationContainers isolationContainers = null)
	{
	}

	private void InitLevitationObjectsDict(Transform objectsContainer)
	{
	}

	private void InitGravitationObjectsDict(Transform objectsContainer)
	{
	}
}
