using System.Collections.Generic;
using Systems;
using Audio;
using Gameplay;
using UniLabs.LogRange;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.Serialization;
using Utils;

[DisallowMultipleComponent]
#if PINWORLD_ENABLE_UTILS_FMOD_DEPENDENT
public class ObjectFocusCamera : MonoBehaviour, IPrebakeHandler, ISerializationCallbackReceiver
#else
public class ObjectFocusCamera : MonoBehaviour, ISerializationCallbackReceiver
#endif
{
	public enum OffsetMode
	{
		CustomPoint = 0,
		ClickSurface = 1
	}

	public enum PanMode
	{
		Default = 0,
		ForceEnabled = 1,
		ForceDisabled = 2,
		ForceEnabledOnFarDistance = 3
	}

	public static readonly List<ObjectFocusCamera> m_ObjectFocusCameras;

	[Tooltip("Переключение на этот фокус поинт разрешен, только если галочка включена")]
	public bool m_enableActivate;

	[Tooltip("Режим Pan. Default - на главном фокус поинте заблокировано, в остальных работает. Enabled/Disable - включено/отключено")]
	public PanMode m_panMode;

	public ObjectFocusCamera m_focusWhenPan;

	[Tooltip("Разрешить переключение на этот фокус поинт через Pan")]
	public bool m_allowPanTo;

	public bool m_useInPanHull;

	[Tooltip("Инвертировать вращение камеры вокруг фокус поинта")]
	public bool m_inverseCamera;

	[LogRange(0.3f, 1f, 2f)]
	public float m_cameraRotationSpeed;

	[Tooltip("Событие при активации этого фокус поинта")]
	public UnityEvent m_onActivate;

	[Tooltip("Событие при деактивации этого фокус поинта(переход к другому)")]
	public UnityEvent m_onDeactivate;

	public AudioSourceFader m_audioSourceFader;

	[Tooltip("Центр фокус поинта задается вручную или определяется в момент тапа, тогда место тапа и будет центром")]
	public OffsetMode m_offsetMode;

	[FormerlySerializedAs("_pointOffset")]
	[Tooltip("Центр вокруг которого вращаемся. Это смещение относительно позиции самого объекта")]
	public Vector3 m_pointOffset;

	[Range(0f, 180f)]
	[Tooltip("Угол конуса предпочтительного направления")]
	public float m_preferredConeAngle;

	[Tooltip("Направление конуса")]
	public Quaternion m_preferredRotation;

	[HideInInspector]
	[SerializeField]
	private float m_defaultDistance;

	[HideInInspector]
	[SerializeField]
	private Vector2 m_minMaxDistance;

	[HideInInspector]
	[SerializeField]
	private bool m_overrideDepthOfField;

	[HideInInspector]
	[SerializeField]
	private float m_focalLengthNear;

	[HideInInspector]
	[SerializeField]
	private float m_focalLengthFar;

	[HideInInspector]
	[SerializeField]
	private float m_focusDistanceNear;

	[HideInInspector]
	[SerializeField]
	private float m_focusDistanceFar;

	[Tooltip("Конфиг для настройки DOF+мин/макс расстояние")]
	[SerializeField]
	private FocusPointRangesConfig _rangesConfig;

	[Tooltip("Ручная настройка DOF+мин/макс расстояние когда конфиг выше не указан")]
	[SerializeField]
	private FocusPointRanges _customRanges;

	[Tooltip("Анимация при переходе на этот фокус поинт. Используется только на главный фокус поинтах при отдалении")]
	public CurveScriptableObject m_overrideSwitchCameraCurve;

	[Tooltip("Позиция камеры для главного фокус поинта")]
	public Transform m_defaultCameraPosObject;

	[Tooltip("Позиция камеры для главного фокус поинта")]
	public Vector3 m_defaultCameraPosOffset;

	[Tooltip("Если галочка стоит то запрещено вращаться пока происходит переход на этот фокус поинт")]
	public bool m_moveToDefaultPosOnZoomOut;

	[Disable]
	[SerializeField]
	private OriginalObjectRef<ObjectFocusCamera>.Type _originalObjectRef;

	private Vector3? _customWorldCenter;

	public FocusPointRangesConfig m_rangesConfig => null;

	public FocusPointRanges m_ranges => null;

	public FocusPointRanges m_customRanges => null;

	public ObjectFocusCamera m_originalObject => null;

	private void Awake()
	{
	}

	private void OnEnable()
	{
	}

	private void OnDisable()
	{
	}

	public Vector3 GetLookPoint()
	{
		return default;
	}

	public void SetCustomWorldCenter(Vector3? worldCenter)
	{
	}

	public Vector3 GetDefaultCameraPos()
	{
		return default;
	}

	public void OnPrebake()
	{
	}

	private void FixCustomRanges()
	{
	}

	public void OnActivate()
	{
	}

	public void OnDeactivate()
	{
	}

	public void CopySettingsFrom(ObjectFocusCamera other, bool copyEvents)
	{
	}

	public void OnBeforeSerialize()
	{
	}

	public void OnAfterDeserialize()
	{
	}
}
