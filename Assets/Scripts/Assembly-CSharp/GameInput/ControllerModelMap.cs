using System;

namespace GameInput
{
	[Serializable]
	public class ControllerModelMap
	{
		public enum ControllerModel
		{
			Unknown = 0,
			Mouse = 1,
			Sony = 2,
			Xbox = 3,
			Nintendo = 4,
			SteamDeck = 5
		}

		public ControllerModel m_controllerModel;

		public string[] m_guids;

		public ControllerModelMap(ControllerModel controllerModel)
		{
		}
	}
}
