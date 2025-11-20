using UnityEngine;

namespace Fantasy.Scripts
{
	[DisallowMultipleComponent]
	public class RandomActive : MonoBehaviour
	{
		[Range(0f, 1f)]
		public float Chance;

		private void Start()
		{
		}
	}
}
