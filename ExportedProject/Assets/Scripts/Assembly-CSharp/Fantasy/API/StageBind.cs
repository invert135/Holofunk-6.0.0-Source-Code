using System;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class StageBind : Attribute
	{
		public string stage { get; private set; }

		public StageBind(string stage)
		{
		}
	}
}
