using TMPro;
using UnityEngine;

[RequireComponent(typeof(TextMeshProUGUI))]
public class LocalizeTextMeshProSimpleFormat : LocalizeTextMeshPro
{
	[SerializeField]
	private string _format;

	protected override string LocalizedTextProcess(string text)
	{
		return null;
	}

	public void SetFormat(string format)
	{
	}
}
