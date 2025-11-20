using UnityEngine;

namespace Fantasy.Scripts
{
	public class HUDBounce : MonoBehaviour
	{
		public bool enableMajorBounce;

		public int majorBounceBeat;

		public float majorBounceIntensity;

		public bool enableMinorBounce;

		public int minorBounceBeat;

		public float minorBounceIntensity;

		public float bounceLerp;

		public bool interpolate;

		[SerializeField]
		private int lastBeat;

		public Vector3 TargetScale;

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		public void Bounce(float intensity = 0f)
		{
		}
	}
}
