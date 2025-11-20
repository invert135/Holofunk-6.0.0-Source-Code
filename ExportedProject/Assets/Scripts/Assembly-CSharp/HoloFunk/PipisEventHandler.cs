using Fantasy.API;
using Fantasy.Game;
using Fantasy.Objects;
using UnityEngine;

namespace HoloFunk
{
	[StageBind("spamton")]
	[ChartTypeBind(CharacterChartType.Opponent)]
	[ChartTypeBind(CharacterChartType.Player)]
	[NoteTypeBind("pipis")]
	public class PipisEventHandler : SongEventHandler
	{
		[Header("Resources")]
		public Sprite[] noteSprites;

		public Sprite arrowSprite;

		[Range(0f, 1f)]
		[Header("Parameters")]
		public float Chance;

		public override void BeforeNoteCreate(NoteData note)
		{
		}

		public override void OnNoteCreate(Note note)
		{
		}
	}
}
