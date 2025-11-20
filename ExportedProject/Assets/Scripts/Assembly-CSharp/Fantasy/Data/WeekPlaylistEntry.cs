using System;
using Fantasy.Dialogue;

namespace Fantasy.Data
{
	[Serializable]
	public class WeekPlaylistEntry
	{
		public DialogueScript PreDialogue;

		public string SongName;

		public DialogueScript PostDialogue;
	}
}
