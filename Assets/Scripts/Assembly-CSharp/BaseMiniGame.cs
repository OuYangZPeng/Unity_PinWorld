using System;
using UnityEngine;
using UnityEngine.Events;

[Serializable]
public abstract class BaseMiniGame : MonoBehaviour
{
	public UnityEvent m_onCompleteEvent;

	public readonly Message m_onComplete;

	public abstract void Activate();

	protected virtual void Complete()
	{
	}
}
