using UnityEngine;

namespace Fantasy.Scripts
{
	public class VibratingObject : MonoBehaviour
	{
		[Header("Parameters")]
		public float BaseVelocity;

		public float VelocityGain;

		public int VelocityGainDelay;

		[SerializeField]
		[Header("Ingame Values")]
		private float velocity;

		[SerializeField]
		private int gainTimer;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		public void ResetVibration()
		{
		}
	}
}
