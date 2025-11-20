using Fantasy.Data;
using Fantasy.Game;
using Fantasy.Objects;

namespace Fantasy.API
{
	[NoteTypeBind("secalt")]
	[ChartTypeBind(CharacterChartType.Other)]
	[NoteTypeBind("primalt")]
	[ChartTypeBind(CharacterChartType.Player)]
	[ChartTypeBind(CharacterChartType.Opponent)]
	public class AltNoteHandler : SongEventHandler
	{
		public override void BeforeNoteCreate(NoteData note)
		{
		}

		public override void OnNoteCreate(Note note)
		{
		}

		public override NoteEventResult OnNoteHit(NoteData note, NoteHitType hit)
		{
			return default(NoteEventResult);
		}
	}
}
