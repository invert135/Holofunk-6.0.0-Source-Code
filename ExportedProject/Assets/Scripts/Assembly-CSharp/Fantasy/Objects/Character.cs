using Fantasy.API;
using Fantasy.Data;
using Fantasy.Game;
using UnityEngine;

namespace Fantasy.Objects
{
	[RequireComponent(typeof(Animator))]
	public class Character : MonoBehaviour
	{
		public bool chartFocus;

		public bool noteHeld;

		public bool missed;

		public FantasyCharacter data;

		public CharacterChartType type;

		public bool CanIdle;

		public bool NoteAnimLocked;

		public string currentAnim;

		public string currentState;

		public string animSuffix;

		private bool justChangedState;

		[SerializeField]
		private int lastBeat;

		[SerializeField]
		private bool losing;

		[SerializeField]
		private bool winning;

		public bool forceWinning;

		public bool forceLosing;

		private Animator animator;

		private bool[] lastStates;

		private int lastStep;

		private void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDestroy()
		{
		}

		public T AddEventHandler<T>() where T : CharacterEventHandler
		{
			return null;
		}

		public void OnNoteHit(NoteData note, NoteHitType hit)
		{
		}

		public void OnNoteHold(NoteData note)
		{
		}

		public void PlayIdleAnim()
		{
		}

		public void PlayNoteAnim(int note, bool miss = false, bool hold = false)
		{
		}

		public bool PrepareAndPlay(string state, bool miss = false, float normalizedTime = 0f)
		{
			return false;
		}

		public bool PlayAnim(string state, float normalizedTime = 0f)
		{
			return false;
		}

		public void ResetForIdle()
		{
		}

		public void SetHeld(bool hold)
		{
		}

		public GameObject GetDeathCharacter()
		{
			return null;
		}

		public void ResetShaderParams()
		{
		}
	}
}
