using Fantasy.Scripts;
using UnityEngine;

namespace Fantasy.Objects
{
	public class CameraFocusPoint : MonoBehaviour
	{
		public int ID;

		public int NoteCamera;

		public bool UseZPos;

		public Vector2[] NoteCameraPositions;

		private CameraScript cameraScript;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public Vector2 GetPosition()
		{
			return default(Vector2);
		}

		private void OnDrawGizmos()
		{
		}
	}
}
