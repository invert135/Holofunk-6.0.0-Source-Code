using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Scripts;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.UI;

namespace Fantasy.Objects
{
	public class NoteLaneController : InputHandler
	{
		private Animator animator;

		private ChartController chartController;

		public GameObject tailHolder;

		public Image underlay;

		private Image image;

		private int laneId;

		public bool canHitNotes;

		public bool autoplay;

		public NoteData[] notes;

		[SerializeField]
		private int noteSpawnIndex;

		[SerializeField]
		private int noteHitIndex;

		[SerializeField]
		private int noteHoldIndex;

		public bool keybindPressed;

		public bool keybindHeld;

		public float noteAngle;

		private float lastAlpha;

		public float alpha;

		public bool visible;

		public NoteSkinLane laneSkin;

		public NoteSkinData noteSkin;

		private bool lastVisible;

		public bool isNoteHeld => false;

		public void Setup(NoteData[] notes, int lane, NoteSkinData noteSkin, bool isPlayer, bool isVisible)
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void onInput(InputAction.CallbackContext obj)
		{
		}

		private void ProcessNoteHold()
		{
		}

		private void UpdateInputs()
		{
		}

		private void OnNoteHit(NoteData note, float ms)
		{
		}

		private void OnNoteHeld(NoteData note)
		{
		}

		private void OnAutoPlayHit(NoteData note)
		{
		}

		private void OnNoteMiss(NoteData note)
		{
		}

		private Note GetNoteByTime(float time)
		{
			return null;
		}

		public void ChangeNoteskin(NoteSkinData noteSkin, bool updateNotes)
		{
		}

		public void ChangeKeybind(string keybind, string ctrlBind)
		{
		}

		public NoteData CurrentNote()
		{
			return null;
		}
	}
}
