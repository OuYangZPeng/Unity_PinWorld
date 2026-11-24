using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class ButtonCheckBox : MonoBehaviour
{
	public readonly Message<bool> m_onToggle;

	[SerializeField]
	private GameObject _checkedObject;

	[SerializeField]
	private GameObject _uncheckedObject;

	[SerializeField]
	private bool _checked;

	private Button _button;

	public bool m_checked
	{
		get
		{
			return false;
		}
		set
		{
		}
	}

	private void Awake()
	{
	}

	private void OnDestroy()
	{
	}

	private void OnClick()
	{
	}

	private void SetChecked(bool isChecked)
	{
	}
}
