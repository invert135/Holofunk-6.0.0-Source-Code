using UnityEngine;

namespace Fantasy.API
{
	public class WaitForStep : CustomYieldInstruction
	{
		private float Step;

		public override bool keepWaiting => false;

		public WaitForStep(float step)
		{
		}
	}
}
