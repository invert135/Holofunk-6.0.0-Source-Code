using UnityEngine;

namespace Fantasy.API
{
	public class WaitBeats : CustomYieldInstruction
	{
		private float Beat;

		public override bool keepWaiting => false;

		public WaitBeats(float beats)
		{
		}
	}
}
