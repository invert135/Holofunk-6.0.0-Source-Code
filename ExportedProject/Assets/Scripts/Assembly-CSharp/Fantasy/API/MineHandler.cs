using System;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class MineHandler : Attribute
	{
		public bool isMine { get; private set; }

		public MineHandler(bool isMine)
		{
		}
	}
}
