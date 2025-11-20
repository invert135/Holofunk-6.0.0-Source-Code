using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Video;

namespace Fantasy.Menus.Credits
{
	public class CreditsIconMenu : MenuSelector
	{
		[Serializable]
		public class CreditsIconData
		{
			[Serializable]
			public class OshiInfo
			{
				public Sprite Mark;

				public string Name;
			}

			public string Name;

			public string URL;

			public Sprite[] Icon;

			public string Role;

			public bool TheFunny;

			public bool TrustTheProcess;

			public Color Color;

			public OshiInfo[] Oshis;

			[TextArea(0, 4)]
			public string About;

			public VideoClip AboutVideo;

			public string[] Works;

			public string[] OtherMods;
		}

		[SerializeField]
		[Header("Data")]
		private CreditsIconData[] data;

		[Header("Objects")]
		public GameObject PreviousMenu;

		public GameObject IconObject;

		public GameObject TextParent;

		public GameObject RoleText;

		public Image backgroundDesat;

		[Header("Description References")]
		public TextMeshProUGUI AboutText;

		public TextMeshProUGUI WorksText;

		public CreditMarks Marks;

		public TextMeshProUGUI OshiText;

		public TextMeshProUGUI OtherModsText;

		public RawImage AboutVideoDisplay;

		public VideoPlayer AboutVideoPlayer;

		public AudioSource AboutAudioSource;

		public GameObject TrustTheProcess;

		[Header("Text Options")]
		public GameObject TextReference;

		public Vector2 StartingPosition;

		public float Spacing;

		private int CurIconIndex;

		private Vector3 InitialTextPosition;

		[Header("Audio Sources")]
		public AudioSource audioSource;

		public float BPM;

		[SerializeField]
		private int lastBeat;

		private float Time => 0f;

		private float Step => 0f;

		private float Beat => 0f;

		protected override void Start()
		{
		}

		private void Update()
		{
		}

		public void Up()
		{
		}

		public void Down()
		{
		}

		public void Back()
		{
		}

		public void Select()
		{
		}

		public override void UpdateSelection()
		{
		}
	}
}
