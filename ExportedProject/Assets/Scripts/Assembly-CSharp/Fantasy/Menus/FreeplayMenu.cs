using System;
using System.Collections.Generic;
using DG.Tweening.Core;
using DG.Tweening.Plugins.Options;
using Fantasy.Game;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Fantasy.Menus
{
	public class FreeplayMenu : MenuSelector
	{
		[Serializable]
		private struct FreeplaySongList
		{
			public string[] songs;
		}

		private static Dictionary<string, int> globalSelections;

		private string[] songs;

		private SongMeta[] songMeta;

		[Header("Freeplay Menu")]
		public string[] SongList;

		public string[] FubukiSongList;

		public string LastScene;

		public string ExtraScene;

		[Header("References")]
		[SerializeField]
		private AudioSource[] MenuMusic;

		[SerializeField]
		private AudioSource Instrumental;

		[SerializeField]
		private AudioSource Vocals;

		[SerializeField]
		private AudioSource SpamtonMusic;

		[SerializeField]
		private FreeplayButton ButtonPrefab;

		[SerializeField]
		private FreeplayButton ExButtonPrefab;

		[SerializeField]
		private FreeplayButton LockedButtonPrefab;

		[SerializeField]
		private GameObject ObjectRoot;

		[SerializeField]
		private Image Background;

		[SerializeField]
		private Image BackgroundFade;

		[SerializeField]
		private Animator LeftArrow;

		[SerializeField]
		private Animator RightArrow;

		[SerializeField]
		private Animator DifficultyImage;

		[SerializeField]
		private TextMeshProUGUI DifficultyText;

		[SerializeField]
		private GameObject Spamton;

		[Header("Parameters")]
		public float ButtonXSpacing;

		public float ButtonYSpacing;

		public float YPaddingAfterSelection;

		public float LerpSpeed;

		public int Difficulty;

		[SerializeField]
		private float targetY;

		[SerializeField]
		private int buttonHeld;

		private int lastSelection;

		private int lastDifficulty;

		private Dictionary<string, Sprite> backgrounds;

		private TweenerCore<Color, Color, ColorOptions> bgTween;

		private bool modifierMenuOpen;

		protected override void Start()
		{
		}

		private void Update()
		{
		}

		private void FixedUpdate()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Left()
		{
		}

		public void Right()
		{
		}

		public void Back()
		{
		}

		public void Select()
		{
		}

		public void ExtrasButton()
		{
		}

		public override void UpdateSelection()
		{
		}

		public void UpdateDifficulty()
		{
		}

		private void ResetMusic(bool resetMenuMusic)
		{
		}
	}
}
