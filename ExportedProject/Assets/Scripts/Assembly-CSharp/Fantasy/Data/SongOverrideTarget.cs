using System;

namespace Fantasy.Data
{
	[Serializable]
	public class SongOverrideTarget
	{
		[Serializable]
		public class ChartInfoTarget
		{
			public int Spawn;

			public string[] Characters;
		}

		public string SongName;

		public string Stage;

		public ChartInfoTarget[] CharacterCharts;
	}
}
