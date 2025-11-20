using UnityEngine;

namespace Fantasy.API
{
	public class WaitForMeasure : CustomYieldInstruction
	{
		private float Measure;

		public override bool keepWaiting => false;

		public WaitForMeasure(float measure)
		{
		}
	}
}
