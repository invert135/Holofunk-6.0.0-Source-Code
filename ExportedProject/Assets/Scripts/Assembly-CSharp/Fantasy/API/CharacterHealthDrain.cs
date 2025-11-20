using Fantasy.Data;
using Fantasy.Game;

namespace Fantasy.API
{
	public class CharacterHealthDrain : CharacterEventHandler
	{
		public string[] ExcludeNoteTypes;

		public float Limit;

		public float HitAmount;

		public float HoldAmount;

		public override void OnNoteHit(NoteData note, NoteHitType hit)
		{
		}

		public override void OnNoteHold(NoteData note)
		{
		}
	}
}
