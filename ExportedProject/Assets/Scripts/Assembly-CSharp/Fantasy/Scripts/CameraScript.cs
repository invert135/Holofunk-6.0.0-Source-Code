using UnityEngine;

namespace Fantasy.Scripts
{
	public class CameraScript : MonoBehaviour
	{
		public Camera Camera;

		public bool interpolate;

		public bool interpolateZ;

		public Vector2 target;

		public float targetZ;

		public float offsetZ;

		public float followSpeed;

		public bool enableNotePan;

		public bool enableMajorBounce;

		public int majorBounceBeat;

		public float majorBounceIntensity;

		public bool enableMinorBounce;

		public int minorBounceBeat;

		public float minorBounceIntensity;

		public float bounceLerp;

		[SerializeField]
		private int lastBeat;

		[Header("Camera Shake")]
		public CameraShake ShakeType;

		public float ShakeTime;

		public float ShakeIntensity;

		private float time;

		private void Start()
		{
		}

		private void FixedUpdate()
		{
		}

		private void Update()
		{
		}

		public void Bounce(float intensity = 0f)
		{
		}

		public void SnapPosition(Vector2 position)
		{
		}

		public void SnapZ(float z)
		{
		}

		public void ShakeCamera(CameraShake shakeType, float time, float intensity)
		{
		}
	}
}
