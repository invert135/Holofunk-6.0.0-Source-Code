using UnityEngine;

namespace Fantasy.Scripts
{
	[ExecuteInEditMode]
	public class LockTransform : MonoBehaviour
	{
		public bool LockPosition;

		public Vector3 Position;

		public bool LockRotation;

		public Vector3 Rotation;

		private void LateUpdate()
		{
		}
	}
}
