using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizeTextMeshProFormat : LocalizeTextMeshPro
{
	[SerializeField]
	private string _format;

	[SerializeField]
	private string[] _args;

	protected override string LocalizedTextProcess(string text)
	{
		return null;
	}
}
