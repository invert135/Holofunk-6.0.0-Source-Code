using System;

namespace Fantasy.Data
{
	[Serializable]
	public class ScoreData
	{
		public static ScoreData Data;

		public ScoreDictionary ChartScores;

		public GameFlags Flags;

		public static string FilePath => null;

		public static ScoreData FromFile()
		{
			return null;
		}

		public void Save()
		{
		}
	}
}
