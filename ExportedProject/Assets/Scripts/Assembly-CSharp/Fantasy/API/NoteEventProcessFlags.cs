using System;

namespace Fantasy.API
{
	[Flags]
	public enum NoteEventProcessFlags : uint
	{
		None = 0u,
		Animation = 1u,
		Health = 2u,
		Score = 4u,
		Splash = 8u
	}
}
