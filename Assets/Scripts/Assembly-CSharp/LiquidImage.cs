using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Serialization;
using UnityEngine.UI;

[RequireComponent(typeof(CanvasRenderer))]
public class LiquidImage : MaskableGraphic
{
	[FormerlySerializedAs("borderOffset")]
	[Header("Thickness / Segments")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _borderOffset;

	[FormerlySerializedAs("horizontalSegments")]
	[Min(0f)]
	[SerializeField]
	private int _horizontalSegments;

	[FormerlySerializedAs("verticalSegments")]
	[Min(0f)]
	[SerializeField]
	private int _verticalSegments;

	[FormerlySerializedAs("cornerRadius")]
	[Header("Corner rounding")]
	[Range(0f, 1f)]
	[SerializeField]
	private float _cornerRadius;

	[FormerlySerializedAs("cornerSegments")]
	[Min(0f)]
	[SerializeField]
	private int _cornerSegments;

	[Header("Sprite")]
	[SerializeField]
	private Sprite m_Sprite;

	private Rect _rect;

	private const float K_EPS = 0.0001f;

	public float BorderOffset
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int HorizontalSegments
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public int VerticalSegments
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public float CornerRadius
	{
		get
		{
			return 0f;
		}
		set
		{
		}
	}

	public int CornerSegments
	{
		get
		{
			return 0;
		}
		set
		{
		}
	}

	public Sprite Sprite
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public override Texture mainTexture => null;

	public Rect m_rect => default;

	protected override void OnPopulateMesh(VertexHelper vh)
	{
	}

	private Vector2[] GenerateRoundedRectPerimeter(Rect rect, int hSeg, int vSeg, float radius, int cSeg)
	{
		return null;
	}

	private static void AddArcUnique(List<Vector2> buffer, Vector2 center, float startDeg, float endDeg, float radius, int segments, Action<float, float> add)
	{
	}

	private Vector2 WorldToUV(Rect rect, Vector2 point, Vector2 uvMin, Vector2 uvSize)
	{
		return default;
	}
}
