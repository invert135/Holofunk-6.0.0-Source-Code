using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class FantasyCharacter
	{
		[HideInInspector]
		public string atlas;

		public FantasyCharacterAnim[] animations;

		[HideInInspector]
		public int maxAnimFrame;

		public bool speakerChar;

		public CharacterIconSet icon;

		public CharacterIconSet altIcon;

		public CharacterIconSet playerIcon;

		public CharacterIconSet playerAltIcon;

		public string[] idleAnim;

		public int idleBeat;

		public string[] noteAnims;

		public bool leftFacing;

		public Color[] healthColors;

		public GameObject deathCharacter;

		public AudioClip deathSound;

		public float deathMusicBPM;

		public AudioClip deathMusic;

		public AudioClip deathConfirm;
	}
}
