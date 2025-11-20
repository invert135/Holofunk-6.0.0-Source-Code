using System;
using UnityEngine;

namespace Fantasy
{
	[CreateAssetMenu(fileName = "Trophies", menuName = "Fantasy/Trophy Database", order = 0)]
	public class TrophyDatabase : ScriptableObject
	{
		[Serializable]
		public struct TrophyInfo
		{
			public int ID;

			public Sprite Icon;

			public Sprite Border;
		}

		[SerializeField]
		private SerializableDictionary<string, TrophyInfo> _data;

		public AudioClip Sound;

		public TrophyInfo this[string key] => default(TrophyInfo);

		public bool Contains(string key)
		{
			return false;
		}
	}
}
