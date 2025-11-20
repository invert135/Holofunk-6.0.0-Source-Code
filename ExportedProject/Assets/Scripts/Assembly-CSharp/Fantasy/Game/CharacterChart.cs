using System;

namespace Fantasy.Game
{
	[Serializable]
	public class CharacterChart
	{
		public bool visible;

		public CharacterChartType chartType;

		public string[] characters;

		public bool noOverride;

		public NoteData[] notes;
	}
}
