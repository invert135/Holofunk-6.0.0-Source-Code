using System;

namespace Fantasy.Game
{
	[Serializable]
	public class BPMInfo
	{
		[NonSerialized]
		public float msTime;

		public float time;

		public float bpm;
	}
}
