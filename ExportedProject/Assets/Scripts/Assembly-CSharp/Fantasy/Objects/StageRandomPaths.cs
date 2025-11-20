using UnityEngine;

namespace Fantasy.Objects
{
	public class StageRandomPaths : MonoBehaviour
	{
		public float PathChance;

		public AudioClip[] PathSounds;

		public PathFollower[] Paths;

		private int lastBeat;

		private void Update()
		{
		}
	}
}
