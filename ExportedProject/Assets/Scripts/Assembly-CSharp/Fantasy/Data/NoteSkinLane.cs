using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class NoteSkinLane
	{
		public GameObject Prefab;

		public Sprite Note;

		public Sprite Hold;

		public Sprite End;

		public bool TiledHold;

		public GameObject[] HitParticles;
	}
}
