using System;

namespace Fantasy.Data
{
	[Serializable]
	public class GameFlags : SerializableDictionary<string, bool>
	{
		public new bool this[string key]
		{
			get
			{
				return false;
			}
			set
			{
			}
		}
	}
}
