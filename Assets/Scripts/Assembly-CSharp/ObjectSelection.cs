using UnityEngine;

public class ObjectSelection
{
	public readonly Message<Vector3> m_onCurrentPosChanged;

	public readonly Message<ObjectFocusCamera> m_onCurrentObjectChanged;

	private ObjectFocusCamera _currentObject;

	private Vector3 _currentLookPos;

	private float _lastSwitchTimeStamp;

	public ObjectFocusCamera m_currentObject
	{
		get
		{
			return null;
		}
		set
		{
		}
	}

	public Vector3 m_currentLookPos
	{
		get
		{
			return default;
		}
		set
		{
		}
	}

	public float GetElapsedTimeSinceSwitchFocus()
	{
		return 0f;
	}
}
