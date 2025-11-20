using System;

namespace Fantasy.Data
{
	[Serializable]
	public class UIStyle
	{
		[Serializable]
		private struct JsonDatabase
		{
			public string[] styles;
		}

		public static bool StyleExists(string style)
		{
			return false;
		}
	}
}
