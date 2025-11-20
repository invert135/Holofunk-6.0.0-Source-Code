using UnityEngine;

namespace Fantasy.API
{
	public class WaitMeasures : CustomYieldInstruction
	{
		private float Measure;

		public override bool keepWaiting => false;

		public WaitMeasures(float measure)
		{
		}
	}
}
