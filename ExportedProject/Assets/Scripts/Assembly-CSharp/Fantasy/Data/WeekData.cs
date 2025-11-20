using System;
using UnityEngine;

namespace Fantasy.Data
{
	[Serializable]
	public class WeekData
	{
		public string Name;

		public Sprite Bg;

		public Sprite Logo;

		public Sprite Icon;

		public Color Color;

		public WeekPlaylistEntry[] Playlist;

		public WeekPlaylistEntry[] PlaylistHoloMem;

		public bool NewTag;

		public string[] ClearFlags;

		[Header("Uncleared")]
		public bool UseUncleared;

		public Sprite BgPre;

		public Sprite LogoPre;

		public Sprite IconPre;

		public Color ColorPre;

		public string[] PlaylistPre;

		[NonSerialized]
		public bool NeedsSave;

		public WeekPlaylistEntry[] CurPlaylist => null;

		public string[] GetSongList()
		{
			return null;
		}
	}
}
