using System;

namespace Fantasy.Data
{
	[Serializable]
	public class OverrideTarget
	{
		public OverrideType Type;

		public string Target;

		public string Replacement;
	}
}
