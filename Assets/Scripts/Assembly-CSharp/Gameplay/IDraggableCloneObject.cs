using Gameplay.JellyJoints;
using UnityEngine;

namespace Gameplay
{
	public interface IDraggableCloneObject
	{
		GameObject m_gameObject { get; }

		Transform m_transform { get; }

		IDraggableCloneObject m_originalCloneObject { get; }

		bool m_isDraggable { get; }

		bool m_allAssembled { get; }

		bool m_alreadyAddedToPanel { get; set; }

		ObjectPartJellyRotationJointGroup m_jellyRotationJointGroup { get; }

		void SetLayer(int layer);

		bool CloneCanPlace();

		void SetItemPair(NestingLevelManager.ItemPair itemPair);

		void UpdateScaleInPanel();
	}
}
