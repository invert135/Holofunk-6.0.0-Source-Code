using UnityEngine;

namespace Fantasy.Scripts
{
	[RequireComponent(typeof(SpriteRenderer))]
	[RequireComponent(typeof(SpriteMask))]
	public class AutoUpdateMask : MonoBehaviour
	{
		private SpriteRenderer spriteRenderer;

		private SpriteMask mask;

		private void Start()
		{
		}

		private void LateUpdate()
		{
		}
	}
}
