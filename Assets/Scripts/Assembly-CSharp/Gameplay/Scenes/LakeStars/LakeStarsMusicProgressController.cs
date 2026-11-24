using Audio;
using UnityEngine;

namespace Gameplay.Scenes.LakeStars
{
	public class LakeStarsMusicProgressController : MonoBehaviour
	{
#if WOODO_ENABLE_FMOD
		[SerializeField]
		private FMODAudioSource _music;
#endif

		private void Awake()
		{
		}
	}
}
