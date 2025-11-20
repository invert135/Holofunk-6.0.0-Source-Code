using UnityEngine;

namespace Fantasy.Scripts
{
	[DisallowMultipleComponent]
	public class GameFlagCheck : MonoBehaviour
	{
		public string Flag;

		public bool State;

		public bool OnlyDisable;

		private void Awake()
		{
		}
	}
}
