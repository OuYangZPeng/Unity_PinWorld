using Audio;
using Common;
using UnityEngine;

namespace Gameplay.Scenes.Lake
{
	public class LakeBoatFishProgressSoundController : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _audioSource;
#endif

		[SerializeField]
		private string _paramName;

		[SerializeField]
		private ObjectPart[] _fishObjectsParts;

		private int _placedCount;

		private int _totalCount;

		private readonly CompositeMessagesDynamic _compositeMessages;

		private void Start()
		{
		}

		private void OnDestroy()
		{
		}

#if PINWORLD_ENABLE_FMOD
		private void OnPlayAudioSource(FMODAudioSource audioSource)
		{
		}
#endif

		private void OnFishPlaced(ObjectPart objectPart, bool withSounds)
		{
		}

		private void OnProgressUpdated()
		{
		}
	}
}
