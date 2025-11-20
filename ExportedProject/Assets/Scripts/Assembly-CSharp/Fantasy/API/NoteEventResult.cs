using Fantasy.Data;

namespace Fantasy.API
{
	public struct NoteEventResult
	{
		public static NoteEventResult Nothing;

		public static NoteEventResult NothingMiss;

		public NoteHitType hit;

		public NoteEventProcessFlags processFlags;

		public NoteEventResult(NoteEventProcessFlags flags, NoteHitType hitType = NoteHitType.None)
		{
			hit = default(NoteHitType);
			processFlags = default(NoteEventProcessFlags);
		}

		public NoteEventResult(NoteHitType hitType)
		{
			hit = default(NoteHitType);
			processFlags = default(NoteEventProcessFlags);
		}

		public NoteEventResult AddResult(NoteEventResult eventResult)
		{
			return default(NoteEventResult);
		}
	}
}
