using UnityEngine;

[CreateAssetMenu(menuName = "Configs/AudioMixerControllerInstaller", fileName = "AudioMixerControllerInstaller")]
public class AudioMixerControllerInstaller : ScriptableObject
{
	public AudioMixerController.Settings m_settings;

	public void InstallBindings()
	{
	}
}
