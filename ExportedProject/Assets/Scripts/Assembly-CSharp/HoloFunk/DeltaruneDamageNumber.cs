using Fantasy.API;
using Fantasy.Data;
using Fantasy.Game;
using TMPro;
using UnityEngine;

namespace HoloFunk
{
	public class DeltaruneDamageNumber : CharacterEventHandler
	{
		public TextMeshPro TextPrefab;

		public AudioClip Sound;

		private float lastHealth;

		private void Update()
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
