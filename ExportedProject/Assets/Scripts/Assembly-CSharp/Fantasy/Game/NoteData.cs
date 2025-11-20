using System;

namespace Fantasy.Game
{
	[Serializable]
	public class NoteData
	{
		public int lane;

		public string type;

		public float time;

		[NonSerialized]
		public float msTime;

		public float length;

		[NonSerialized]
		public float originalLength;

		[NonSerialized]
		public bool isMine;

		[NonSerialized]
		public float scrollSpeed;

		[NonSerialized]
		public float hitWindowMult;

		public void ConvertData(BPMInfo[] bpmInfo, float beats)
		{
		}
	}
}
