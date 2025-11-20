using Fantasy.Data;
using Fantasy.Game;
using UnityEngine;

namespace Fantasy.API
{
	public class SansEventHandler : CharacterEventHandler
	{
		public AudioClip LeftScream;

		private AudioSource CurrentSource;

		private void Awake()
		{
		}

		protected override void Start()
		{
		}

		private void OnEnable()
		{
		}

		private void OnDisable()
		{
		}

		private void OnDestroy()
		{
		}

		public override void OnNoteHit(NoteData note, NoteHitType hit)
		{
		}

		public override void OnNoteHold(NoteData note)
		{
		}
	}
}
