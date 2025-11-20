using System.Collections.Generic;
using Fantasy.Objects;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Fantasy.Menus
{
	public class GalleryMenu : MenuSelector
	{
		[Header("Settings")]
		public string[] HolomemExceptions;

		[Header("Image References")]
		public Image display;

		[Header("Video References")]
		public VideoPlayer player;

		public RawImage videoImage;

		[Header("Audio References")]
		public AudioSource audioSource;

		[Header("Other References")]
		public TextMeshProUGUI numberDisplay;

		public ResourceDatabase imageCollection;

		public GameObject PreviousMenu;

		[Header("Reference Layers")]
		public GameObject imageLayer;

		public GameObject videoLayer;

		public GameObject audioLayer;

		private RenderTexture videoRender;

		public string[] keys;

		public Dictionary<string, Sprite> images;

		public Dictionary<string, VideoClip> videos;

		public Dictionary<string, AudioClip> audios;

		private bool isVideo;

		private bool isAudio;

		private bool isImage;

		private AudioSource[] menuMusic;

		protected override void Awake()
		{
		}

		protected override void Start()
		{
		}

		public override void UpdateSelection()
		{
		}

		public void Enter()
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

		private void ResetMusic(bool enableMain)
		{
		}
	}
}
