using System;

namespace Fantasy.Game
{
	[Serializable]
	public class Chart
	{
		public int timeSigNumerator;

		public int timeSigDenominator;

		public BPMInfo[] bpms;

		public float scrollSpeed;

		public float healthGainMult;

		public float healthLossMult;

		public int lanes;

		public bool countdown;

		public float offset;

		public CharacterChart[] characterCharts;

		public bool middleScroll;

		public string stage;

		public string uiStyle;

		public static Chart Read(string path)
		{
			return null;
		}

		public static Chart FromString(string text)
		{
			return null;
		}

		public void Format()
		{
		}
	}
}
