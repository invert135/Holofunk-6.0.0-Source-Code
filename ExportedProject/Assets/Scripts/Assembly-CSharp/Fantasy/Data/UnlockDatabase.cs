using System;
using UnityEngine;

namespace Fantasy.Data
{
	[CreateAssetMenu(fileName = "UnlockData", menuName = "Fantasy/Unlock Database", order = 0)]
	public class UnlockDatabase : ScriptableObject
	{
		[Serializable]
		public class UnlockInfo
		{
			public string TextID;

			public Sprite Icon;

			public Sprite Border;
		}

		[SerializeField]
		private SerializableDictionary<string, UnlockInfo> _data;

		public AudioClip Sound;

		public UnlockInfo this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Add(string key, UnlockInfo value)
		{
		}

		public bool ContainsKey(string key)
		{
			return false;
		}
	}
}
