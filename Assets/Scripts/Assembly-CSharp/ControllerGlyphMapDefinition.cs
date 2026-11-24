using System;
using System.Collections.Generic;
using Rewired;
using UnityEngine;

[CreateAssetMenu(fileName = "ControllerGlyphMapDefinition", menuName = "Configs/Input/Controller Glyph Mapping")]
public class ControllerGlyphMapDefinition : ScriptableObject
{
	[Serializable]
	private class ControllerMapPair
	{
		public string Name;

		public string ControllerGuid;

		public InputGlyphMapDefinition IconMap;
	}

	[SerializeField]
	private InputGlyphMapDefinition defaultPSMap;

	[SerializeField]
	private InputGlyphMapDefinition defaultXboxMap;

	[SerializeField]
	private InputGlyphMapDefinition defaultSwitchMap;

	[SerializeField]
	private InputGlyphMapDefinition gamepadMap;

	[SerializeField]
	private InputGlyphMapDefinition keyboardMap;

	[SerializeField]
	private InputGlyphMapDefinition mouseMap;

	[SerializeField]
	private ControllerMapPair[] controllerMaps;

	private Dictionary<string, InputGlyphMapDefinition> _controllerIdMap;

	public InputGlyphMapDefinition m_gamepadMap => null;

	public InputGlyphMapDefinition m_keyboardMap => null;

	public InputGlyphMapDefinition m_mouseMap => null;

	public static void GetElementMapsForAction(string actionName, Player player, Controller controller, List<ActionElementMap> resultElementMaps)
	{
	}

	public InputGlyphMapDefinition GetMapForHardware(Controller controller)
	{
		return null;
	}

	public bool GetIconsForAction(string actionName, Player player, List<InputIcon> inputIcons)
	{
		return false;
	}

	public string GetIconTagForInput(ActionElementMap elementMap, string colorHexValue)
	{
		return null;
	}

	public InputIcon GetIconForInput(ActionElementMap elementMap, out InputGlyphMapDefinition iconMap)
	{
		iconMap = null;
		return null;
	}

	private Controller GetPlatformDefaultController()
	{
		return null;
	}

	private void EnsureControllerMaps()
	{
	}

	private void FillInputIcons(List<InputIcon> inputIcons, InputGlyphMapDefinition iconMap, Player player, Controller controller, string actionName)
	{
	}

	private void FillInputIcons(ControllerMapPair controllerIconMap, int actionId, List<InputIcon> resultInputIcons)
	{
	}
}
