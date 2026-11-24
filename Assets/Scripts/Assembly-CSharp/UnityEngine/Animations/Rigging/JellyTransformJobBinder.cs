namespace UnityEngine.Animations.Rigging
{
	public class JellyTransformJobBinder<T> : AnimationJobBinder<JellyTransformJob, T> where T : struct, IAnimationJobData, IJellyTransformData
	{
		public override JellyTransformJob Create(Animator animator, ref T data, Component component)
		{
			return default;
		}

		public override void Destroy(JellyTransformJob job)
		{
		}
	}
}
