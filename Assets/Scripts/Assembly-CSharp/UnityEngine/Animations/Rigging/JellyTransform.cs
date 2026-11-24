namespace UnityEngine.Animations.Rigging
{
	[DisallowMultipleComponent]
	[AddComponentMenu("Animation Rigging/Jelly Transform")]
	public class JellyTransform : RigConstraint<JellyTransformJob, JellyTransformData, JellyTransformJobBinder<JellyTransformData>>
	{
		protected override void OnValidate()
		{
		}
	}
}
