using System;

namespace HoloFunk.SpamtonShop
{
	[Serializable]
	public class TalkText
	{
		public string Name;

		public string[] Lines;

		public bool HasRepeat;

		public string RepeatName;

		public string[] RepeatLines;

		[NonSerialized]
		public bool IsRead;
	}
}
