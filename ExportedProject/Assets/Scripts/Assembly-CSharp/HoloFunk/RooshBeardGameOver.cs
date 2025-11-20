using Fantasy.API;
using UnityEngine;

namespace HoloFunk
{
	public class RooshBeardGameOver : GameOverEvent
	{
		[Range(0f, 1f)]
		public float Chance;

		public Sprite Sprite;

		public float BPM;

		public AudioClip Music;

		public AudioClip RetrySound;

		public AudioClip Quote;

		public float RotateTime;

		private bool active;

		public override void OnDeath()
		{
		}

		public override void OnLoadMusic()
		{
		}
	}
}
