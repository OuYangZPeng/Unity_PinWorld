using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using Systems;
using Configs;
using GameInput;
using Gameplay;
using Gameplay.Animations;
using Gameplay.Components;
using Gameplay.JellyJoints;
using Gameplay.Objects;
using Gameplay.Scenes;
using Subtitles;
using UI.Components;
using UI.HUD;
using UnityCommon.Data;
using UnityEngine;
using UnityEngine.Animations.Rigging;
using UnityEngine.Events;
using UnityEngine.Rendering;
using UnityEngine.Serialization;
using Utils;

[RequireComponent(typeof(GuidComponent))]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
public class ObjectPart : MonoBehaviour, IBeforePrebakeHandler, IPrebakeHandler, ISerializationCallbackReceiver, IDraggableCloneObject
#else
public class ObjectPart : MonoBehaviour, ISerializationCallbackReceiver, IDraggableCloneObject
#endif
{
	public enum ObjectPartType
	{
		Panel = 0,
		Levitation = 1,
		Gravitation = 2
	}

	public enum MaterialMode
	{
		Original = 0,
		WhiteInScene = 1,
		WhiteInPanel = 2,
		LockedInPanel = 3
	}

	public enum OverrideLookMode
	{
		Inherit = 0,
		Custom = 1
	}

	private struct ShadowCasterInfo
	{
		public Renderer m_renderer;

		public ShadowCastingMode m_originalShadowCastingMode;
	}

	public Material m_replaceMaterial;

	public Material m_replaceMaterialInPanel;

	public Material m_lockedMaterialInPanel;

	public IgnoreGrayscaleMaterialsConfig m_ignoreToReplaceMaterialsConfig;

	[HideInInspector]
	public bool m_isCompoundPart;

	[HideInInspector]
	public int m_compoundLevel;

	[HideInInspector]
	[SerializeField]
	private bool m_assembled;

	public SnapConfig m_snapConfig;

	[HideInInspector]
	public bool m_isPlaced;

	[Range(0.1f, 1.5f)]
	public float m_scaleInPanel;

	[Range(0f, 1f)]
	public float m_assistancePriority;

	public PlacingSettings m_placeSettings;

	[FormerlySerializedAs("m_placeSoundConfig")]
	public BaseSoundSFX m_placeSoundSFX;

	public VibrationPresetConfig m_customPlacingVibrationPreset;

	public int m_objectSize;

	public BaseObjectAnimator m_objectAnimator;

	[SerializeField]
	private ObjectPartJellyRotationJointGroup _jellyRotationJointGroup;

	public CreateOverrideTransformsForJellyJoints m_createOverrideTransformsForJelly;

	public ObjectFocusCamera m_objectFocusCamera;

	public Transform m_childCompoundObject;

	[FormerlySerializedAs("m_hideCurrentVisuals")]
	public bool m_hideSelfVisuals;

	public Transform m_wallsContainer;

	[Header("Default Camera Position")]
	public OverrideLookMode m_overrideLookMode;

	public bool m_useHintPreferredView;

	public HintCameraPosInfo m_hintCameraPosInfo;

	public bool m_dontAutoAddToPanel;

	[HideInInspector]
	[SerializeField]
	private bool _lockedInPanel;

	public RepliqueReference m_replique;

	[Header("Mini Game")]
	public MiniGameStarter m_miniGame;

	[SerializeField]
	private SerializedHashSet<Renderer>.Type _renderers;

	[SerializeField]
	private Dictionary<Renderer, Material[]> _rendererMaterials;

	[Disable]
	[SerializeField]
	private SkinnedMeshRenderer[] _skinnedMeshRenderers;

	public int m_groupID;

	[SerializeField]
	private bool _autoplaceClones;

	[NonSerialized]
	public bool m_readyForPlace;

	[NonSerialized]
	public DoorObjectAnimator m_doorObjectAnimator;

	[SerializeField]
	private ObjectOcclusionChecker _objectOcclusionChecker;

	[Disable]
	[SerializeField]
	private OriginalObjectRef<ObjectPart>.Type _originalObjectRef;

	[HideInInspector]
	[SerializeField]
	private List<CollectableObject> _collectableObjects;

	[SerializeField]
	[ButtonField("AddToPanel", null, ButtonFieldAttribute.ButtonEnableMode.Playmode, false, -1, -1f, 1f, 1f, 1f, false)]
	private bool _addToPanel;

	public UnityEvent m_onPlacedAtStartEvent;

	public UnityEvent m_onPlaceEvent;

	public readonly Message<ObjectPart, bool> m_onPlace;

	public readonly Message<bool> m_lockedChanged;

	private ObjectPlacementController _placementController;

	private ObjectsPanel _objectsPanel;

	private AudioMixerController.Settings _audioMixerSettings;

	private IgnoreGrayscaleMaterialsConfig _globalIgnoreToReplaceMaterialsConfig;

	private CollectableObjectGlobalConfig _config;

	private ProjectConfig _projectConfig;

	private static readonly List<Renderer> OBJECT_RENDERERS;

	private static readonly List<Material> MATERIALS;

	private static readonly List<Component> COMPONENTS;

	private static readonly HashSet<SkinnedMeshRenderer> _SkinnedMeshRenderers;

	private static readonly int RECEIVE_SHADOWS;

	private static readonly List<OverrideTransform> _OverrideTransforms;

	[NonSerialized]
	public bool m_disableSoundsWithAnim;

	[NonSerialized]
	public ObjectPartType m_objectPartType;

	private GuidComponent _guidComponent;

	private ObjectFader _objectFader;

	private bool _isPanelMode;

	private bool _initialized;

	private bool _grayscaled;

	private bool _grayscaledForPanel;

	private MaterialMode _materialMode;

	private ObjectFocusCamera _cachedParentFocusPoint;

	private NestingLevelManager.ItemPair _itemPair;

	private LockedIconView _lockedIcon;

	private Vector3 _lockedIconScale;

	private List<ShadowCasterInfo> _shadowCasterInfos;

	private bool _disableLockIcon;

	public ObjectPart m_originalObject => null;

	public IDraggableCloneObject m_originalCloneObject => null;

	public Dictionary<Renderer, Material[]> m_rendererMaterials => null;

	public ObjectPartJellyRotationJointGroup m_jellyRotationJointGroup => null;

	public bool m_lockedInPanel
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	public ObjectFocusCamera m_cachedParentFocusPoint => null;

	public bool m_allAssembled => false;

	public bool m_isDraggable => false;

	public bool m_autoPlaceClones => false;

	public ObjectOcclusionChecker m_objectOcclusionChecker => null;

	public GuidComponent m_guidComponent => null;

	public GameObject m_gameObject => null;

	public Transform m_transform => null;

	public object m_diContainer => null;

	public List<CollectableObject> m_collectableObjects => null;

	public bool m_isPanelMode => false;

	public bool m_grayscaled => false;

	public SkinnedMeshRenderer[] m_skinnedMeshRenderers => null;

	public bool m_alreadyAddedToPanel { get; set; }

	private void Awake()
	{
	}

	private void Init()
	{
	}

	private void Start()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	private void OnDestroy()
	{
	}

	public void SetAssembled(bool value = true)
	{
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void SetCollectableObjects(List<CollectableObject> collectableObjects)
	{
	}

	public bool HasAnyNotCollectedObject()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool IsFaded()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool CloneCanPlace()
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public bool SceneObjectReadyForPlace(bool checkFaded)
	{
		return false;
	}

	public bool IsOccluded(Vector3 raycastOrigin, int layerMask)
	{
		return false;
	}

	public bool IsOccluded(Vector3 raycastOrigin)
	{
		return false;
	}

	public bool IsOccludedCenter(Vector3 raycastOrigin, int layerMask)
	{
		return false;
	}

	public bool IsOccludedCenter(Vector3 raycastOrigin)
	{
		return false;
	}

	[MethodImpl(MethodImplOptions.AggressiveInlining)]
	public void ShakeDoor()
	{
	}

	private ObjectFocusCamera RecursiveSearchParentFocusPoint(Transform t)
	{
		return null;
	}

	public void SetPanelMode(bool panelMode)
	{
	}

	public void ApplyGrayscale(bool forPanel, bool updateMaterials)
	{
	}

	public void RevertGrayscale()
	{
	}

	public void UpdateMaterials()
	{
	}

	public void UpdateMaterials(MaterialMode materialMode)
	{
	}

	private void SetMaterialMode(MaterialMode materialMode)
	{
	}

	public void SetItemPair(NestingLevelManager.ItemPair itemPair)
	{
	}

	private void UpdateLockIcon()
	{
	}

	public void DisableLockIcon()
	{
	}

	public void UpdateScaleInPanel()
	{
	}

	public void Place()
	{
	}

	public void Place(bool playWithSoundAndAnim)
	{
	}

#if PINWORLD_ENABLE_FMOD
	private void PreparePlaceSFX(BaseSoundSFX.EventInfo eventInfo)
	{
	}
#endif

	public void AddToPanel()
	{
	}

	public void AddToPanel(int insertIndex)
	{
	}

	public static void PrepareRenderersForPanel(GameObject go)
	{
	}

	public void OnBeforePrebake()
	{
	}

	public void OnPrebake()
	{
	}

	private void OnValidate()
	{
	}

	private ObjectPart GetCloneWithJelly()
	{
		return null;
	}

	public ObjectPart GetClone(bool combineSkinnedMeshes)
	{
		return null;
	}

	public ObjectPart GetCloneWithoutComponents(bool combineSkinnedMeshes, bool destroyAnimators)
	{
		return null;
	}

	public void SetLayer(int layer)
	{
	}

	private void OnLockStateChanged(bool lockedInPanel)
	{
	}

	public void SetShadowCasterEnabled(bool shadowCasterEnabled)
	{
	}

	public void SetLightProbeTransform(Transform t)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}

	private void OnPostGroupIDGUI()
	{
	}
}
