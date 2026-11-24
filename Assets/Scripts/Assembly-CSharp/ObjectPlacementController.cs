using Gameplay;
using UnityEngine;

public class ObjectPlacementController : MonoBehaviour
{
	public BaseSoundSFX m_defaultPlaceSoundSFX;

	private ObjectPartPlaceHandler _objectPartPlaceHandler;

	private MiniGamesManager _miniGamesManager;

	private void Awake()
	{
	}

	private void Start()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnObjectPlaced(NestingLevelManager.ItemPair itemPair, ObjectPart part)
	{
	}

	private void CheckEmptyMeshes()
	{
	}
}
