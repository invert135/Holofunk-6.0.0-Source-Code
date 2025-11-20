using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;
using UnityEngine;

namespace Fantasy.API
{
	public abstract class SongEventHandler : MonoBehaviour
	{
		[HideInInspector]
		protected ChartController ChartController;

		protected virtual void Start()
		{
		}

		public abstract void BeforeNoteCreate(NoteData note);

		public abstract void OnNoteCreate(Note note);

		public virtual NoteEventResult OnNoteHit(NoteData note, NoteHitType hit)
		{
			return default(NoteEventResult);
		}

		public virtual NoteEventResult OnNoteHeld(NoteData note)
		{
			return default(NoteEventResult);
		}

		public virtual NoteEventResult OnNoteMiss(NoteData note)
		{
			return default(NoteEventResult);
		}
	}
}
