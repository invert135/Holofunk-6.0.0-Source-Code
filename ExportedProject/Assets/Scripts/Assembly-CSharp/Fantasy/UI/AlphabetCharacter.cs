using System.Collections.Generic;
using UnityEngine;

namespace Fantasy.UI
{
	public class AlphabetCharacter : MonoBehaviour
	{
		public static char[] alphabet;

		public static char[] numbers;

		public static char[] symbols;

		private Animator animator;

		private char character;

		private static Dictionary<char, Vector3> NormalOffsets;

		private static Dictionary<char, Vector3> BoldOffsets;

		private void Start()
		{
		}

		private void Update()
		{
		}

		public void SetLetter(char character, AlphabetCharacterType type)
		{
		}

		private void PlayNormalLetter()
		{
		}

		private void PlayNormalSpecial()
		{
		}

		private void PlayBold()
		{
		}

		private void PlayBoldSpecial()
		{
		}
	}
}
