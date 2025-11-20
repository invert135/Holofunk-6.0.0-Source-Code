using UnityEngine;

namespace Fantasy.Data
{
	[CreateAssetMenu(fileName = "StringDictionary", menuName = "Fantasy/String Dictionary", order = 0)]
	public class StringDictionaryAsset : ScriptableObject
	{
		[SerializeField]
		private StringDictionary _data;

		public string this[string key]
		{
			get
			{
				return null;
			}
			set
			{
			}
		}

		public void Add(string key, string value)
		{
		}

		public bool ContainsKey(string key)
		{
			return false;
		}
	}
}
