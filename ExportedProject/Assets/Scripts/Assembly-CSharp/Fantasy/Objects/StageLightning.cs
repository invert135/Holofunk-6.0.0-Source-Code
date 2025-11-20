using UnityEngine;

namespace Fantasy.Objects
{
	public class StageLightning : MonoBehaviour
	{
		public float LightningChance;

		public AudioClip[] LightningSounds;

		public SpriteRenderer[] LightningTargets;

		public int MaximumStepDelay;

		public int MinimumStepDelay;

		private int lightningDelay;

		private int lastBeat;

		private void Update()
		{
		}
	}
}
