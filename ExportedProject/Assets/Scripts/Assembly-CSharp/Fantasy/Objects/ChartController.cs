using Fantasy.Data;
using Fantasy.Game;
using Fantasy.UI;
using UnityEngine;

namespace Fantasy.Objects
{
	public class ChartController : MonoBehaviour
	{
		public int index;

		public int focusPosIndex;

		public CameraFocusPoint camFocusPoint;

		public CharacterChart chart;

		public Character[] characters;

		public NoteLaneController[] noteLanes;

		public AudioClip hitSound;

		public Judgement judgement;

		public HitTiming hitTiming;

		public HealthBar healthBar;

		public NoteSkinData noteSkin;

		public int[] currentSequence;

		private float lastHoldLength;

		private int lastAnimNote;

		private int thisFrameAnimNote;

		public bool IsHoldingNote => false;

		public void Setup(CharacterChart chart, int lanes, int index, string style, AudioClip hitSound)
		{
		}

		public void UpdateUI(string style)
		{
		}

		private void Update()
		{
		}

		private void LateUpdate()
		{
		}

		public void OnNoteHit(NoteData note, NoteHitType hit, float timing)
		{
		}

		public void OnNoteHeld(NoteData note)
		{
		}

		public void ResetHoldNotes()
		{
		}

		public void ChangeNoteskin(string name, bool updateNotes)
		{
		}

		public void ChangeNoteskin(NoteSkinData noteSkin, bool updateNotes)
		{
		}

		public void RemapInputs(int[] sequence)
		{
		}
	}
}
