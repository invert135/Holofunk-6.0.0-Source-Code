using UnityEngine;

namespace Fantasy.API
{
	public class WaitSeconds : CustomYieldInstruction
	{
		private float Time;

		public override bool keepWaiting => false;

		public WaitSeconds(float seconds)
		{
		}
	}
}
