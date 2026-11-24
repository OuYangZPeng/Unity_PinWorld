using System;
using TMPro;
using UnityEngine;

[Serializable]
public class InputIcon
{
	public string Comment;

	public int InputId;

	public TMP_SpriteAsset SpriteAsset;

	public Sprite IconSprite;

	public Color IconColor;

	public string IconLabel;

	private string _tag;

	public string GetIconTag(TMP_SpriteAsset fallbackSpriteAsset, string colorHexValue)
	{
		return null;
	}

	public string GetIconTag(string fallbackSpriteAssetName, string colorHexValue)
	{
		return null;
	}
}
