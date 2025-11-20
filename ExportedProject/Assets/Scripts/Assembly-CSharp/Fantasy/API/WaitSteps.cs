using UnityEngine;

namespace Fantasy.API
{
	public class WaitSteps : CustomYieldInstruction
	{
		private float Step;

		public override bool keepWaiting => false;

		public WaitSteps(float steps)
		{
		}
	}
}
