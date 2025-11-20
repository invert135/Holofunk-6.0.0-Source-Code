using System;
using System.Collections.Generic;
using Fantasy.Data;
using Fantasy.Dialogue;
using Fantasy.Scripts;
using UnityEngine;

namespace Fantasy.Game
{
	[RequireComponent(typeof(DontDestroyOnLoad))]
	public class StoryModeController : SingletonMonoBehaviour<StoryModeController>
	{
		[Serializable]
		public enum StorySequenceType
		{
			PreDialogue = 0,
			Song = 1,
			PostDialogue = 2
		}

		[Serializable]
		public struct StorySequenceEntry
		{
			public StorySequenceType Type;

			public int PlaylistIndex;
		}

		public WeekData Episode;

		public string Difficulty;

		public int SequenceIndex;

		public SongMeta[] Playlist;

		public bool Freeplay;

		public List<StorySequenceEntry> StorySequence;

		private DialogueBox dialogueBox;

		public bool IsComplete => false;

		private void Start()
		{
		}

		public void BeginStoryMode(WeekData episode, string difficulty)
		{
		}

		public void BeginStoryMode(string songName, string difficulty, string endingScene)
		{
		}

		public bool ContinueStory()
		{
			return false;
		}
	}
}
