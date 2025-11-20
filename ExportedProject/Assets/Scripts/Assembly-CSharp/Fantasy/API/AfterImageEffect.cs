using Fantasy.Data;
using Fantasy.Game;
using UnityEngine;

namespace Fantasy.API
{
	public class AfterImageEffect : CharacterEventHandler
	{
		private GameObject afterImageParent;

		public Material Material;

		public Color Color;

		public float FadeTime;

		public float TrailVelocity;

		public float NoteTrailVelocity;

		public Vector2[] NoteTrailDirection;

		public int StepInterval;

		private int timer;

		private int lastStep;

		protected override void Start()
		{
		}

		private void Update()
		{
		}

		private void OnDisable()
		{
		}

		private void OnEnable()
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

		public void CreateAfterImage()
		{
		}

		public void CreateAfterImage(Vector2 velocity)
		{
		}
	}
}
