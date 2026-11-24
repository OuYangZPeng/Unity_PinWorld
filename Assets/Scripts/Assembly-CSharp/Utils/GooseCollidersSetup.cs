using UnityEngine;

namespace Utils
{
	public class GooseCollidersSetup : MonoBehaviour
	{
		[SerializeField]
		private Transform _customBonesRoot;

		[SerializeField]
		private SkinnedMeshRenderer _bodyMeshRenderer;

		[Header("Bones")]
		[SerializeField]
		private Transform _body;

		[SerializeField]
		private Transform _neck;

		[SerializeField]
		private Transform _neck2;

		[SerializeField]
		private Transform _neck3;

		[SerializeField]
		private Transform _head;

		[SerializeField]
		private Transform _legL;

		[SerializeField]
		private Transform _legL001;

		[SerializeField]
		private Transform _footL;

		[SerializeField]
		private Transform _legR;

		[SerializeField]
		private Transform _legR001;

		[SerializeField]
		private Transform _footR;

		[Header("-Instances(Don't Change)-")]
		[SerializeField]
		private Transform _bodyInstance;

		[SerializeField]
		private Transform _neckInstance;

		[SerializeField]
		private Transform _neck2Instance;

		[SerializeField]
		private Transform _neck3Instance;

		[SerializeField]
		private Transform _headInstance;

		[SerializeField]
		private Transform _legLInstance;

		[SerializeField]
		private Transform _legL001Instance;

		[SerializeField]
		private Transform _footLInstance;

		[SerializeField]
		private Transform _legRInstance;

		[SerializeField]
		private Transform _legR001Instance;

		[SerializeField]
		private Transform _footRInstance;
	}
}
