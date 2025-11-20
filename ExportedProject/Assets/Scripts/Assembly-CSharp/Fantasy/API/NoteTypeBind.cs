using System;

namespace Fantasy.API
{
	[AttributeUsage(AttributeTargets.Class, AllowMultiple = true)]
	public class NoteTypeBind : Attribute
	{
		public string noteType { get; private set; }

		public NoteTypeBind(string noteType)
		{
		}
	}
}
