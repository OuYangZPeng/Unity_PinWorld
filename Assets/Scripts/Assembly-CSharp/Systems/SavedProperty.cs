namespace Systems
{
	public sealed class SavedProperty<T> : IProperty
	{
		private string _settingName;

		private readonly T _defaultValue;

		private T _value;

		private bool _loaded;

		public T value
		{
			get
			{
				return default;
			}
			set
			{
			}
		}

		public string settingName
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public SavedProperty(T defaultValue)
		{
		}

		public SavedProperty(string settingName, T defaultValue)
		{
		}

		public void SetSettingName(string name)
		{
		}

		public void LoadSetting()
		{
		}

		public void SaveSetting(bool saveToDisk = true)
		{
		}

		public void ResetSetting()
		{
		}
	}
}
