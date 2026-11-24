using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class LiquidImageWave : LiquidImage
{
	[FormerlySerializedAs("spring")]
	[Header("Wave physics")]
	[Tooltip("«Жёсткость» возврата")]
	[Min(0.001f)]
	[SerializeField]
	private float _spring;

	[Tooltip("Затухание (exp-damp)")]
	[FormerlySerializedAs("damping")]
	[Min(0.001f)]
	[SerializeField]
	private float _damping;

	[Tooltip("Передача к соседям")]
	[FormerlySerializedAs("spread")]
	[Min(0.001f)]
	[SerializeField]
	private float _spread;

	[Tooltip("Сила импульса от мыши")]
	[FormerlySerializedAs("force")]
	[Min(0.001f)]
	[SerializeField]
	private float _force;

	[Tooltip("Радиус влияния (px)")]
	[FormerlySerializedAs("radius")]
	[Range(0.001f, 1f)]
	[SerializeField]
	private float _radius;

	[Min(0.001f)]
	[SerializeField]
	private float _maxVelocity;

	private readonly List<Vector2> _baseOuter;

	private readonly List<Vector2> _offset;

	private readonly List<Vector2> _velocity;

	private Vector2? _lastMouseLocal;

	private Camera _camera;

	private const float FixedDt = 1f / 60f;

	private const int MaxSubSteps = 8;

	private float _accumulator;

	protected override void Awake()
	{
	}

	protected override void OnEnable()
	{
	}

	private void OnApplicationFocus(bool hasFocus)
	{
	}

	public void ResetOffsets()
	{
	}

	private void Update()
	{
	}

	private void StepSimulation(float dt, int n)
	{
	}

	private void UpdateCursor()
	{
	}

	public void ApplyImpulseScreenPos(Vector2 screenPosPrev, Vector2 screenPos, float impulse, float radius)
	{
	}

	public void ApplyImpulseLocal(Vector2 localPos, Vector2 impulse, float radius)
	{
	}

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}
}
