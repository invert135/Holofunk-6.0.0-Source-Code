using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;
using UnityEngine;

namespace Fantasy.API
{
	public abstract class CharacterEventHandler : MonoBehaviour
	{
		[HideInInspector]
		public Character Character;

		protected virtual void Start()
		{
		}

		public abstract void OnNoteHit(NoteData note, NoteHitType hit);

		public abstract void OnNoteHold(NoteData note);
	}
}
