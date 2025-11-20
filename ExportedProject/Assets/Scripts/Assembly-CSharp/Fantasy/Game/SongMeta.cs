using System;
using Fantasy.Dialogue;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace Fantasy.Game
{
	[CreateAssetMenu(fileName = "meta", menuName = "Fantasy/Song Metadata", order = 1)]
	public class SongMeta : ScriptableObject
	{
		public new string name;

		[TextArea(1, 2)]
		public string artist;

		public string week;

		public bool useVocals;

		public bool isEx;

		public bool freeplayDialogue;

		public bool IgnoreCharacter;

		public bool DisallowPlayOpponent;

		public bool RequireUnlock;

		public bool SwitchLosingAndWinningInPlayOpponentMode;

		public bool HolomemDisable;

		public bool NewTag;

		public string[] ClearFlags;

		public SongDifficulty[] difficulties;

		public string initDifficulty;

		public AssetReferenceSprite icon;

		public AssetReferenceSprite selectedIcon;

		public AssetReferenceSprite background;

		public Color[] colors;

		public AssetReferenceGameObject loadingScreen;

		[NonSerialized]
		public bool locked;

		public DialogueScript PreSongDialogue;

		public DialogueScript PostSongDialogue;

		public SongDifficulty GetDifficulty(int index, bool extra = false)
		{
			return null;
		}

		public SongDifficulty GetDifficulty(string name, bool extra = false)
		{
			return null;
		}

		public int FindDifficulty(string name)
		{
			return 0;
		}

		public bool HasDifficulty(string name)
		{
			return false;
		}
	}
}
