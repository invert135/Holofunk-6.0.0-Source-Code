using UnityEngine;

namespace Fantasy.Data
{
	[CreateAssetMenu(fileName = "CharacterDatabase", menuName = "Fantasy/Character Databse", order = 0)]
	public class CharacterDatabase : ScriptableObject
	{
		public string Name;

		public bool RequireUnlock;

		public bool AllowInStory;

		public Sprite Icon;

		public Sprite IconSelected;

		public AudioClip Sound;

		public OverrideTarget[] Overrides;

		public SongOverrideTarget[] SongOverrides;

		public static CharacterDatabase GetCharacter(int index)
		{
			return null;
		}

		public static CharacterDatabase GetCurrentCharacter()
		{
			return null;
		}

		public static CharacterDatabase[] GetCharacters()
		{
			return null;
		}
	}
}
