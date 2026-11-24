using System;
using System.Collections.Generic;
using Rewired;
using Rewired.Data.Mapping;
using RewiredConsts;
using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

[CreateAssetMenu(fileName = "InputGlyphMapDefinition", menuName = "Configs/Input/Input Glyph Mapping")]
public class InputGlyphMapDefinition : ScriptableObject
{
	[Serializable]
	private struct ActionIconOverride
	{
		[ActionIdProperty(typeof(RewiredConsts.Action))]
		public int ActionId;

		public InputIcon InputIcon;
	}

	[Serializable]
	private struct NamedIconOverride
	{
		public string SpriteName;

		public InputIcon InputIcon;
	}

	public bool UseTemplateIds;

	public TMP_SpriteAsset DefaultSpriteAsset;

	[SerializeField]
	[FormerlySerializedAs("inputIcons")]
	private InputIcon[] _inputIcons;

	[SerializeField]
	private ActionIconOverride[] _actionIconOverrides;

	[SerializeField]
	private NamedIconOverride[] _namedIconOverrides;

	[SerializeField]
	private InputIcon _tiltIcon;

	[SerializeField]
	private HardwareJoystickMap _hardwareMap;

	private static List<ControllerTemplateElementTarget> _elementTargets;

	public InputIcon TiltIcon => null;

	public static int GetTemplatedInputId(ActionElementMap elementMap)
	{
		return 0;
	}

	public InputIcon GetInputIcon(ActionElementMap elementMap, Controller controller)
	{
		return null;
	}

	public InputIcon GetInputIcon(int inputId, int actionId)
	{
		return null;
	}

	public InputIcon GetInputIcon(string spriteName)
	{
		return null;
	}

	public InputIcon GetInputIcon(int inputId)
	{
		return null;
	}
}
