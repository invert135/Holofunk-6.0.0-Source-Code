using System;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = false)]
	public class NoteSkinBind : Attribute
	{
		public string noteSkin { get; private set; }

		public NoteSkinBind(string noteSkinData)
		{
		}
	}
}
