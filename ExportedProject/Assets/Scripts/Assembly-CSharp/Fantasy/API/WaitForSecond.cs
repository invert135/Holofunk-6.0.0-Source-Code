using UnityEngine;

namespace Fantasy.API
{
	public class WaitForSecond : CustomYieldInstruction
	{
		private float Time;

		public override bool keepWaiting => false;

		public WaitForSecond(float seconds)
		{
		}
	}
}
