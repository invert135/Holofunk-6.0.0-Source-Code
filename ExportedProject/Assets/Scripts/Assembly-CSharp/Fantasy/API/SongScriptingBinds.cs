using System;
using System.Collections.Generic;
using Fantasy.Data;
using Fantasy.Game;

namespace Fantasy.API
{
	public static class SongScriptingBinds
	{
		public struct EventBindContext
		{
			public string[] songs;

			public string[] stages;

			public string[] noteTypes;

			public CharacterChartType[] chartTypes;

			public bool isMine;

			public NoteSkinData noteSkin;
		}

		public static Dictionary<Type, EventBindContext> EventHandlers;

		public static Type[] SongScripts;

		private static Dictionary<Type, EventBindContext> GetEventHandlers()
		{
			return null;
		}

		private static void AddEventHandler(ref Dictionary<Type, EventBindContext> binds, Type type)
		{
		}

		private static Type[] GetSongScripts()
		{
			return null;
		}
	}
}
