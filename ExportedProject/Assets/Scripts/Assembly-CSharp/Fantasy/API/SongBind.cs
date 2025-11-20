using System;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class SongBind : Attribute
	{
		public string song { get; private set; }

		public SongBind(string song)
		{
		}
	}
}
