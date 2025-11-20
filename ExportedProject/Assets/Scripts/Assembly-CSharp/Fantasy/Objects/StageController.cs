using UnityEngine;

namespace Fantasy.Objects
{
	public class StageController : MonoBehaviour
	{
		[Header("Stage Data")]
		public ObjectDictionary StageResources;

		[Header("Camera Data")]
		public bool SnapCameraZ;

		public float CameraZ;

		private void Start()
		{
		}
	}
}
