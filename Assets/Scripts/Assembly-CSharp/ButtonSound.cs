using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonSound : MonoBehaviour
{
	private Button _button;

	public AudioSource m_audioSource;

	public AudioClip m_sound;

	[Range(0f, 1f)]
	public float m_volume;

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnClick()
	{
	}
}
