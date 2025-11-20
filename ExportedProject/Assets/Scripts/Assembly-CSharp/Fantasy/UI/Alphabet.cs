using System.Collections.Generic;
using UnityEngine;

namespace Fantasy.UI
{
	public class Alphabet : MonoBehaviour
	{
		public string CurrentString;

		public AlphabetCharacterType Type;

		public AlphabetCharacter[] characters;

		private static Dictionary<char, string> SymbolAnims;

		[HideInInspector]
		public float Width;

		public Alphabet(string str = "", AlphabetCharacterType type = AlphabetCharacterType.Bold)
		{
		}

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void CreateString(string str, AlphabetCharacterType type)
		{
		}
	}
}
