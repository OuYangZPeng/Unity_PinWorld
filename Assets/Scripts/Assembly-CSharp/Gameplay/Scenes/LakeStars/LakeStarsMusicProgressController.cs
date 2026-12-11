using Audio;
using UnityEngine;

namespace Gameplay.Scenes.LakeStars
{
	public class LakeStarsMusicProgressController : MonoBehaviour
	{
#if PINWORLD_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		private void Awake()
		{
		}
	}
}
