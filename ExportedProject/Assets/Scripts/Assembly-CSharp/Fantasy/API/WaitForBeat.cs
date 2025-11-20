using UnityEngine;

namespace Fantasy.API
{
	public class WaitForBeat : CustomYieldInstruction
	{
		private float Beat;

		public override bool keepWaiting => false;

		public WaitForBeat(float beat)
		{
		}
	}
}
