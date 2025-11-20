using System;

namespace Fantasy.Data
{
	[Serializable]
	public class ScoreDataValue
	{
		public int score;

		public ScoreRank rank;

		public ClearType clear;

		public int oppScore;

		public ScoreRank oppRank;

		public ClearType oppClear;

		public ScoreDataValue(int chartScore, ScoreRank chartRank, ClearType clear, bool player = true)
		{
		}
	}
}
