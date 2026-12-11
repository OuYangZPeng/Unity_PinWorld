using System.Collections.Generic;
using Configs;
using Data;
using Gameplay;
using Gameplay.Objects;
using Gameplay.ObjectsLoaders;
using Subtitles;
using UnityEngine;
using UnityEngine.Events;

[DisallowMultipleComponent]
[RequireComponent(typeof(ObjectPart))]
[RequireComponent(typeof(NestingObjectHighlighter))]
public class NestingObject : BasePostLoadStateHandler
{
	[Range(0f, 100f)]
	[SerializeField]
	private float _unlockProgress;

	[SerializeField]
	private GameObject _outline;

	[SerializeField]
	private bool _autoCreateOutlineObject;

#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
	[CustomInspectorName("Icon(Obsolete)", false)]
#endif
	[SerializeField]
	private GameObject _icon;

	[SerializeField]
	private NestingObjectZoomView _zoomIcon;

	[SerializeField]
	private bool _autoChangeLayer;

	[SerializeField]
	private BaseSoundSFX _enterNestingSFX;

	[SerializeField]
	private BaseSoundSFX _unlockSFX;

	[SerializeField]
	private bool _enableRepliquesInside;

	[SerializeField]
	private UnityEvent _onAwakeNestingClone;

	[SerializeField]
	private List<NestingObject> _sortedNestingsForHint;

	private LevelSwitcher _levelSwitcher;

	private NestingLevelManager _nestingLevelManager;

	private SubtitlesController _subtitlesController;

	private ObjectPartPlaceHandler _objectPartPlaceHandler;

	private ProjectConfig _projectConfig;

	public readonly Message m_onUnlock;

	private static Transform _DisabledObject;

	private static readonly List<Component> _Components;

	private static readonly List<Material> _Materials;

	private bool _unlocked;

	private bool _initializedCalled;

	private readonly Dictionary<GameObject, int> _cachedObjectsLayers;

	public readonly SingleChannelValueBoolOr m_disableEnterNesting;

	private ObjectPart _objectPart;

	private NestingObjectHighlighter _nestingObjectHighlighter;

	private bool _hovered;

	private int _awakeFrame;

	public List<NestingObject> m_sortedNestingsForHint => null;

	public bool m_enableRepliquesInside => false;

	public ObjectPart m_objectPart => null;

	public NestingObjectHighlighter m_nestingObjectHighlighter => null;

	public override void OnPostLoadState()
	{
	}

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void Start()
	{
	}

	private void OnDisable()
	{
	}

	private void RevertLayers()
	{
	}

	private void SetVisualsEnabled(bool visualsEnabled)
	{
	}

	private void AutoChangeLayerRecursive(Transform t)
	{
	}

	private GameObject CloneOnlyVisuals(Transform t, Transform targetParent)
	{
		return null;
	}

	private void RemoveAllNonVisualComponents(Transform t)
	{
	}

	private void OnSubtitlesInitialized()
	{
	}

	public bool CanEnter()
	{
		return false;
	}

	public void EnterToNesting()
	{
	}

	public void OnEntered()
	{
	}

	private void UpdateUnlockedState()
	{
	}

	private void OnStoryObjectPlaced(NestingLevelManager.ItemPair itemPair)
	{
	}

	public void ManualPlaceObject()
	{
	}

	public void ManualPlaceObject(bool silent)
	{
	}

	public void SetHovered(bool hovered)
	{
	}

	private void UpdateIconVisible()
	{
	}

	public void ManualUnlock()
	{
	}
}
